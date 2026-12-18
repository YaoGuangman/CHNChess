using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//

namespace CHNChess.AI
{
    /// <summary>
    /// 定义移动信息坐标结构
    /// </summary>
    public struct Move
    {
        public int Depth;               //所属层
        public Chess MChess;            //移动的棋子
        public Point StartPoint;        //起始位置
        public Point EndPoint;          //结束位置
    }

    /// <summary>
    /// AI类
    /// </summary>
    public class AI_Search
    {
        //创建局面估值
        private AI_Evaluate evalutate = new AI_Evaluate();
        //创建历史记录表
        private AI_ScoreList scoreList = new AI_ScoreList();

        //---------------------------------------着法生成-----------------------------------------------

        /// <summary>
        /// 获取当前棋面上指定阵营所有移动信息列表
        /// </summary>
        /// <param name="iTeam">指定阵营</param>
        /// <param name="nDepth">深度标示</param>
        /// <returns>返回：所有可移动信息列表</returns>
        private List<Move> GetPossibleMoveList(Team iTeam)
        {
            //所有可移动信息列表
            List<Move> moveList = new List<Move>();

            //遍历棋盘，获取每个起始位置棋子情况
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    //遍历棋盘，获取每个结束位置棋子情况
                    for (int m = 1; m <= 9; m++)
                    {
                        for (int n = 1; n <= 10; n++)
                        {
                            //移动点坐标结构
                            Move move = new Move();
                            move.StartPoint.X = i;
                            move.StartPoint.Y = j;
                            move.EndPoint.X = m;
                            move.EndPoint.Y = n;

                            //如果起始位置棋子不是空位
                            if (ChessBoard.arrChessBoard[i, j] != Chess.NoneChess)
                            {
                                //如果指定阵营为红色，则获取所有红色棋子走法
                                if (iTeam == Team.Red)
                                {
                                    //如果棋子允许移动，则将移动信息保存到队列（开始位置的棋子可以从开始位置移动到结束位置）
                                    switch (ChessBoard.arrChessBoard[i, j])
                                    {
                                        case (Chess.RedShuai):
                                            if (ChessRules.JiangMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedShuai;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedShi):
                                            if (ChessRules.ShiMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedShi;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedXiang):
                                            if (ChessRules.XiangMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedXiang;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedJv):
                                            if (ChessRules.JvMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedJv;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedMa):
                                            if (ChessRules.MaMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedMa;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedPao):
                                            if (ChessRules.PaoMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedPao;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.RedBing):
                                            if (ChessRules.BingMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.RedBing;
                                                moveList.Add(move);
                                            }
                                            break;
                                    }
                                }
                                //如果指定阵营为黑色，则获取所有黑色棋子走法
                                else if (iTeam == Team.Black)
                                {
                                    //如果棋子允许移动，则将移动信息保存到队列（开始位置的棋子可以从开始位置移动到结束位置）
                                    switch (ChessBoard.arrChessBoard[i, j])
                                    {
                                        case (Chess.BlackJiang):
                                            if (ChessRules.JiangMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackJiang;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackShi):
                                            if (ChessRules.ShiMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackShi;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackXiang):
                                            if (ChessRules.XiangMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackXiang;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackJv):
                                            if (ChessRules.JvMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackJv;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackMa):
                                            if (ChessRules.MaMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackMa;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackPao):
                                            if (ChessRules.PaoMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackPao;
                                                moveList.Add(move);
                                            }
                                            break;
                                        case (Chess.BlackZu):
                                            if (ChessRules.BingMoveRule(move.StartPoint, move.EndPoint))
                                            {
                                                move.MChess = Chess.BlackZu;
                                                moveList.Add(move);
                                            }
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return moveList;
        }

        //---------------------------------------搜索移动方式算法-----------------------------------------------

        /// <summary>
        /// 搜索到的最好的棋子移动方式
        /// </summary>
        public Move chessBestMove;

        // 搜索开始时间
        private DateTime startTime = new DateTime();
        // 最大搜索时间
        private int maxSeconds;
        // 当前搜索的最大搜索深度（随着迭代逐步加深）
        private int nMaxDepth;

        /// <summary>
        /// 搜索默认黑方最好的棋子移动方式
        /// </summary>
        /// <param name="searchMaxDepth">设定的最大的搜索深度</param>
        /// <param name="searchMaxSeconds">设定最大的搜索时间</param>
        /// <returns>返回：最佳的移动信息</returns>
        public Move SearchBestMove(int searchMaxDepth, int searchMaxSeconds)
        {
            //克隆当前棋盘数组
            Chess[,] cloneChessBoard = new Chess[11, 12];
            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    cloneChessBoard[i, j] = ChessBoard.arrChessBoard[i, j];
                }
            }

            //重置分数记录表分数
            scoreList.ResetHistoryScore();


            //•••••••••••••••迭代深化搜索•••••••••••••••  
            //如果设置的最大搜索时间大于0，则进行迭代搜索算法
            if (searchMaxSeconds > 0)
            {
                //设置最大的搜索时间
                maxSeconds = searchMaxSeconds;

                //设置开始搜索的时间
                startTime = DateTime.Now;
                //备份最佳走法
                Move backupMove = new Move();

                //设置最大搜索深度
                for (nMaxDepth = 1; nMaxDepth <= searchMaxDepth; nMaxDepth++)
                {
                    //AlphaBeta剪枝算法，获取最好的移动方式，并保存到bestMove
                    if (AlphaBeta(nMaxDepth, -20000, 20000) != 66666)
                    {
                        backupMove = chessBestMove;//备份移动方式
                    }
                }
                chessBestMove = backupMove;//还原备份
            }
            //•••••••••••••••普通搜索方式•••••••••••••••
            //如果设置的最大搜索时间小于等于0，则进行普通的搜索算法
            else
            {
                //设置最大搜索深度
                nMaxDepth = searchMaxDepth;

                //AlphaBeta剪枝算法，获取最好的移动方式，并保存到bestMove
                AlphaBeta(nMaxDepth, -20000, 20000);
            }


            //还原棋盘数组镜像
            ChessBoard.arrChessBoard = cloneChessBoard;

            return chessBestMove;
        }

        /// <summary>
        /// AlphaBeta剪枝算法引擎
        /// </summary>
        /// <param name="nDepth">当前搜索深度</param>
        /// <param name="alpha">极小值</param>
        /// <param name="beta">极大值</param>
        /// <returns>返回：极小值</returns>
        private int AlphaBeta(int nDepth, int alpha, int beta)
        {
            //最佳走法的序号
            int chessBestMoveNum = -1;


            //•••••••••••••••检查胜利••••••••••••••
            //检查游戏是否结束（其中：(Team)((nMaxDepth - nDepth) % 2) 运算结果为Team=1标示的阵营为黑方）
            if (ChessRules.ValidTeamIsWin((Team)((nMaxDepth - nDepth) % 2)))
            {
                //我方胜利，返回极大值
                return beta;
            }
            else if (ChessRules.ValidTeamIsWin((Team)((nMaxDepth - nDepth) % 3)))
            {
                //对手胜利，返回极小值
                return alpha;
            }


            //•••••••••••••••局面评估••••••••••••••
            //如果搜索到最后一层则返回评估结果
            if (nDepth <= 0)
            {
                //返回：指定阵营的当前局面估值   【叶子节点取估值】
                return evalutate.Eveluate((Team)((nMaxDepth - nDepth) % 2));
            }


            //•••••••••••••••着法排序••••••••••••••
            //获取当前棋面上所有可允许的移动列表,保存到moveList列表
            List<Move> moveList = GetPossibleMoveList((Team)((nMaxDepth - nDepth) % 2));
            //按照历史纪录表分数降序排序移动信息列表
            moveList = scoreList.MoveListDescSort(moveList);


            //•••••••••••••••时间迭代加深••••••••••••••
            //如果设置的最大搜索时间大于0，则进行迭代搜索算法
            if (maxSeconds > 0)
            {
                //调整底层节点排列顺序，如果此走法在上次迭代中是chessBestMove,则将其排在第一位【迭代加深】
                if (nDepth == nMaxDepth && nMaxDepth > 1)
                {
                    //遍历所有可移动列表
                    for (int i = 0; i < moveList.Count; i++)
                    {
                        if (moveList[i].StartPoint.X == chessBestMove.StartPoint.X && moveList[i].StartPoint.Y == chessBestMove.StartPoint.Y && moveList[i].EndPoint.X == chessBestMove.EndPoint.X && moveList[i].EndPoint.Y == chessBestMove.EndPoint.Y)
                        {
                            //交换两个走法的位置
                            moveList[i] = moveList[0];
                            moveList[0] = chessBestMove;
                        }
                    }
                }
            }

            //遍历所有可移动列表
            for (int i = 0; i < moveList.Count; i++)
            {
                //如果设置的最大搜索时间大于0，则进行迭代搜索算法
                if (maxSeconds > 0)
                {
                    //在指定时间结束搜索
                    if (nDepth == nMaxDepth)
                    {
                        if ((DateTime.Now - startTime).TotalSeconds >= maxSeconds)
                        {
                            return 66666;//返回终止搜索标志
                        }
                    }
                }


                //•••••••••••••••递归走法••••••••••••••
                //执行移动  【产生子节点】
                Chess chess = DoMove(moveList[i]);
                //递归，对手阵营的下一层局面估值  【递归搜索子节点】
                int score = -AlphaBeta(nDepth - 1, -beta, -alpha);
                //撤销移动  【撤销搜索过的子节点】
                UndoMove(moveList[i], chess);
                if (score > alpha)
                {
                    alpha = score;//保存最大值

                    //如果达到最大搜索深度，则返回当前移动信息
                    if (nDepth == nMaxDepth)
                    {
                        chessBestMove = moveList[i];
                        chessBestMoveNum = i; //记录最佳走法的序号
                    }
                }
                if (alpha >= beta)
                {
                    chessBestMoveNum = i; //记录最佳走法的序号
                    break;//放弃搜索剩下的节点【beta剪枝】
                }
            }


            //•••••••••••••••历史分数记录••••••••••••••
            //如果有最佳走法序号，则说明发现最佳走法，则保存最佳走法到历史表中
            if (chessBestMoveNum != -1)
            {
                scoreList.SetHistoryScore(moveList[chessBestMoveNum], nDepth);
            }

            return alpha;//返回极大值
        }

        //----------------------------------------移动棋子----------------------------------------------

        /// <summary>
        /// 移动棋子
        /// </summary>
        /// <param name="move">移动信息</param>
        /// <returns>返回:被吃的棋子</returns>
        private Chess DoMove(Move move)
        {
            //被吃点的棋子
            Chess chess = ChessBoard.arrChessBoard[move.EndPoint.X, move.EndPoint.Y];

            //交换棋子信息，将结束点棋子变为开始点棋子
            ChessBoard.arrChessBoard[move.EndPoint.X, move.EndPoint.Y] = ChessBoard.arrChessBoard[move.StartPoint.X, move.StartPoint.Y];//移动棋子
            ChessBoard.arrChessBoard[move.StartPoint.X, move.StartPoint.Y] = Chess.NoneChess;//清空原位

            //返回被吃的棋子
            return chess;
        }

        /// <summary>
        /// 撤销移动
        /// </summary>
        /// <param name="move">移动信息</param>
        /// <param name="chess">曾经被吃的棋子</param>
       private void UndoMove(Move move, Chess chess)
        {
            //拷回原位
            ChessBoard.arrChessBoard[move.StartPoint.X, move.StartPoint.Y] = ChessBoard.arrChessBoard[move.EndPoint.X, move.EndPoint.Y];

            //还原被吃棋子
            ChessBoard.arrChessBoard[move.EndPoint.X, move.EndPoint.Y] = chess;
        }
    }
}
