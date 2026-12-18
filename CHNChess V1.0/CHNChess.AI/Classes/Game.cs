using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//
using System.Resources;//
using System.Media;//
using System.Collections;//

namespace CHNChess.AI
{
    /// <summary>
    /// 游戏类
    /// </summary>
    public class Game
    {
        //创建画图板
        private Graphics chessGraphics;
        //创建棋子
        private ChessMan chessMan;
        //创建棋盘
        private ChessBoard chessBoard;
        // 开局库文件路径
        private string mdbChessBookFilePath;
        //创建AI
        private AI_Search search = new AI_Search();

        /// <summary>
        /// 定义玩家常量【标示玩家永远是红方】
        /// </summary>
        private const Team RedPlayer = Team.Red;

        /// <summary>
        /// 构造函数初始化新的绘图板
        /// </summary>
        /// <param name="graphics">GDI+</param>
        /// <param name="chessBookFilePath">开局库文件路径</param>
        public Game(Graphics graphics, string chessBookFilePath)
        {
            //获取绘图板
            chessGraphics = graphics;

            //初始化棋子和棋盘
            chessMan = new ChessMan(graphics);
            chessBoard = new ChessBoard(graphics);

            //设置开局库文件路径
            mdbChessBookFilePath = chessBookFilePath;
        }

        //---------------------------------------初始化-----------------------------------------------

        // 最大搜索深度，默认为1层
        private int searchMaxDepth = 1;
        // 最大的搜索时间，默认为1秒（如果小于等于0，则为不限定时间）
        private int searchMaxSeconds = 1;
        // 是否使用开局库
        private bool isApplyChessBook = false;
        // 是否镜像绘制棋子
        private bool isMirrorChessMan = false;

        /// <summary>
        /// 开始游戏(设置信息)
        /// </summary>
        /// <param name="nSearchDepth">设置最大搜索深度</param>
        /// <param name="nSearchSeconds">设置最大搜索时间</param>
        /// <param name="applyChessBook">设置是否使用开局库</param>
        /// <param name="mirrorChessMan">设置是否镜像绘制棋子</param>
        public void Start(int nSearchDepth, int nSearchSeconds, bool applyChessBook, bool mirrorChessMan)
        {
            //设置最大搜索深度
            searchMaxDepth = nSearchDepth;

            //设置最大搜索时间
            searchMaxSeconds = nSearchSeconds;

            //设置是否使用开局库
            isApplyChessBook = applyChessBook;

            //设置镜像棋子
            isMirrorChessMan = mirrorChessMan;

            //绘制标准棋盘,如果需要镜像棋子（制作出类似玩家执黑的效果，实际还是执红，只不过红色棋子图片更改为黑色棋子图片）
            chessBoard.NewChessBoard(isMirrorChessMan);

            //清除缓存的信息
            chessBestMoveTemp = new Move();
            lastChessBoard = new Stack();
            gameMoveList = new List<string>();
            gameWinnerResult = "*";
            chessCheckedStatus = false;
            selectedChess = Chess.NoneChess;
            downCount = 0;
        }

        //---------------------------------------游戏中-----------------------------------------------

        //记录AI最好移动方式（用于判断将军）
        private Move chessBestMoveTemp = new Move();
        //记录棋盘数组的堆栈 （用于悔棋）
        private Stack lastChessBoard = new Stack();

        /// <summary>
        /// 记录的比赛棋谱
        /// </summary>
        public List<string> gameMoveList = new List<string>();

        /// <summary>
        /// 记录的比赛结果，“红先胜”用“1-0”表示，“黑先胜”用“0-1”表示，和棋用“1/2-1/2”表示，未知用“*”表示。
        /// </summary>
        public string gameWinnerResult = "*";

        //棋子选中状态
        private bool chessCheckedStatus = false;
        //被选中棋子枚举值
        private Chess selectedChess = Chess.NoneChess;
        //被选中的棋子坐标，落子坐标
        private Point selectPoint, downPoint;
        //记录电脑落子次数(用于摆脱开局库)
        private int downCount = 0;

        /// <summary>
        /// 用户下棋
        /// </summary>
        /// <param name="x">鼠标点击的坐标X</param>
        /// <param name="y">鼠标点击的坐标Y</param>
        /// <returns>返回：游戏结果</returns>
        public string PersonChessDown(int x, int y)
        {
            string gameResultInfo = null;

            //获取嵌入资源
            ResourceManager resource = new ResourceManager(typeof(Resource));
            SoundPlayer soundPlayer = new SoundPlayer();

            //限定鼠标在指定范围内点击有效
            if (x < 50 * 10 && x > 50 && y < 50 * 11 && y > 50)
            {
                //将鼠标点击位置转换为坐标点
                int chessBoardX = (int)Math.Floor((double)x / 50);
                int chessBoardY = (int)Math.Floor((double)y / 50);

                //如果状态是没有选中，或者选中的是玩家（红方）自己的棋子
                if (!chessCheckedStatus || ChessRules.ValidChessIsTeam(RedPlayer, ChessBoard.arrChessBoard[chessBoardX, chessBoardY]))
                {
                    //选择点为点击点
                    selectPoint.X = chessBoardX;
                    selectPoint.Y = chessBoardY;

                    //判断是玩家（红方）棋子与否，如果是玩家棋子则可以选中棋子
                    if (ChessRules.ValidChessIsTeam(RedPlayer, ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y]))
                    {
                        //设置棋子选择状态为：已点取
                        chessCheckedStatus = true;
                        selectedChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];

                        //根据棋盘数组绘制棋子，绘制标示框，播放资源文件中游戏音频
                        chessBoard.ChessBoardDraw(ChessBoard.arrChessBoard, isMirrorChessMan);//刷新界面
                        Image chessTag = (Image)resource.GetObject("Hint");
                        chessGraphics.DrawImage(chessTag, chessBoardX * 50, chessBoardY * 50, chessTag.Width, chessTag.Height);
                        soundPlayer = new SoundPlayer(resource.GetStream("Sound_Click"));//播放音频
                        soundPlayer.Play();
                    }
                }
                else
                {
                    //将鼠标点击的位置转化为棋盘的下棋点
                    downPoint.X = chessBoardX;
                    downPoint.Y = chessBoardY;

                    //判断是玩家（红方）棋子与否，如果不是玩家棋子则可以吃或走棋
                    if (!ChessRules.ValidChessIsTeam(RedPlayer, ChessBoard.arrChessBoard[downPoint.X, downPoint.Y]))
                    {
                        //判断棋子是否可以移动
                        if (ChessRules.ValidAllowMove(selectPoint, downPoint))
                        {
                            //移动棋子
                            DoMoveStep(selectPoint, downPoint);

                            //设置棋子选择状态为：未点取
                            chessCheckedStatus = true;
                            selectedChess = Chess.NoneChess;

                            //记录玩家（红方）移动到棋谱
                            Move personMove = new Move();
                            personMove.StartPoint = selectPoint;
                            personMove.EndPoint = downPoint;
                            gameMoveList.Add("PS：" + ChessManual.WriteChessManualStep(personMove));

                            //根据棋盘数组绘制玩家落子棋子，绘制标示框，播放资源文件中游戏音频
                            chessBoard.ChessBoardDraw(ChessBoard.arrChessBoard, isMirrorChessMan);//刷新界面
                            Image chessTag = (Image)resource.GetObject("Hint");
                            chessGraphics.DrawImage(chessTag, chessBoardX * 50, chessBoardY * 50, chessTag.Width, chessTag.Height);
                            soundPlayer = new SoundPlayer(resource.GetStream("Sound_Move"));//播放音频
                            soundPlayer.Play();

                            //--------------------------------------------电脑下棋-------------------------------------------------

                            //电脑走棋
                            Move chessBestMove = new Move();
                            try
                            {
                                if (downCount < 10 && isApplyChessBook)
                                {
                                    //如果在10步以内，并且可以使用开局库，则使用开局库走法
                                    chessBestMove = ChessBook.GetChessBookBestMove(personMove, mdbChessBookFilePath);
                                    //如果没有获取到最佳的走法，则使用AI下棋
                                    if (chessBestMove.MChess==Chess.NoneChess)
                                    {
                                        chessBestMove = search.SearchBestMove(searchMaxDepth, searchMaxSeconds);
                                    }
                                    DoMoveStep(chessBestMove.StartPoint, chessBestMove.EndPoint);
                                }
                                else
                                {
                                    //如果在10步以外，或者不可以使用开局库，则使用AI下棋
                                    chessBestMove = search.SearchBestMove(searchMaxDepth, searchMaxSeconds);
                                    DoMoveStep(chessBestMove.StartPoint, chessBestMove.EndPoint);
                                }
                            }
                            catch
                            {
                                //如果出现错误，则使用AI下棋
                                chessBestMove = search.SearchBestMove(searchMaxDepth, searchMaxSeconds);
                                DoMoveStep(chessBestMove.StartPoint, chessBestMove.EndPoint);
                            }

                            //增加电脑落子次数
                            downCount++;

                            //检查AI是否被将死（如果AI返回的最好移动结果还是上次的结果，则说明AI被将死），检查是否胜利
                            if (chessBestMoveTemp.StartPoint.X == chessBestMove.StartPoint.X && chessBestMoveTemp.StartPoint.Y == chessBestMove.StartPoint.Y && chessBestMoveTemp.EndPoint.X == chessBestMove.EndPoint.X && chessBestMoveTemp.EndPoint.Y == chessBestMove.EndPoint.Y)
                            {
                                gameResultInfo = "恭喜：AI老将被将死,游戏结束";
                                gameWinnerResult = "1-0";
                            }
                            if (ChessRules.ValidTeamIsWin(Team.Red))
                            {
                                gameResultInfo = "恭喜：AI老将已死翘翘，玩家胜利";
                                gameWinnerResult = "1-0";
                            }
                            else if (ChessRules.ValidTeamIsWin(Team.Black))
                            {
                                gameResultInfo = "悲剧：玩家老将已驾鹤西去，AI胜利";
                                gameWinnerResult = "0-1";
                            }

                            //保存记录（用于做胜负信息判断）
                            chessBestMoveTemp = chessBestMove;//保存AI移动方式
                            gameMoveList.Add("AI：" + ChessManual.WriteChessManualStep(chessBestMove));//保存电脑记录到棋谱

                            //根据棋盘数组绘制电脑落子棋子，绘制标示框，播放资源文件中游戏音频
                            chessBoard.ChessBoardDraw(ChessBoard.arrChessBoard, isMirrorChessMan);//刷新界面
                            chessTag = (Image)resource.GetObject("Hint");
                            chessGraphics.DrawImage(chessTag, chessBestMove.StartPoint.X * 50, chessBestMove.StartPoint.Y * 50, chessTag.Width, chessTag.Height);
                            chessGraphics.DrawImage(chessTag, chessBestMove.EndPoint.X * 50, chessBestMove.EndPoint.Y * 50, chessTag.Width, chessTag.Height);
                            soundPlayer = new SoundPlayer(resource.GetStream("Sound_Move"));//播放音频
                            soundPlayer.Play();
                        }
                    }
                }
            }

            //克隆当前棋盘数组,然后保存到堆栈（用于悔棋）
            Chess[,] cloneChessBoard = new Chess[11, 12];
            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    cloneChessBoard[i, j] = ChessBoard.arrChessBoard[i, j];
                }
            }
            lastChessBoard.Push(cloneChessBoard);

            //返回游戏胜利信息
            return gameResultInfo;
        }

        /// <summary>
        /// 移动棋子
        /// </summary>
        /// <param name="startPoint">开始点坐标</param>
        /// <param name="endPoint">结束点坐标</param>
        private void DoMoveStep(Point startPoint, Point endPoint)
        {
            //交换棋子信息，将结束点棋子变为开始点棋子
            ChessBoard.arrChessBoard[endPoint.X, endPoint.Y] = ChessBoard.arrChessBoard[startPoint.X, startPoint.Y];//移动棋子
            ChessBoard.arrChessBoard[startPoint.X, startPoint.Y] = Chess.NoneChess;//清空原位
        }

        /// <summary>
        /// 用户悔棋
        /// </summary>
        public void UndoMoveStep()
        {
            //如果堆栈数大于0
            if (lastChessBoard.Count > 1)
            {
                //清理AI缓存，防止判输
                chessBestMoveTemp = new Move();

                //获取最后一个棋盘盘面的堆栈
                lastChessBoard.Pop();
                ChessBoard.arrChessBoard = (Chess[,])lastChessBoard.Pop();

                //根据棋盘数组绘制棋子，绘制标示框
                chessBoard.ChessBoardDraw(ChessBoard.arrChessBoard, isMirrorChessMan);

                //设置棋子选择状态为：未点取
                chessCheckedStatus = true;
                selectedChess = Chess.NoneChess;
            }
        }

        /// <summary>
        /// 刷新棋盘
        /// </summary>
        public void RefreshChessBoard()
        {
            chessBoard.ChessBoardDraw(ChessBoard.arrChessBoard, isMirrorChessMan);//刷新界面
        }
    }
}
