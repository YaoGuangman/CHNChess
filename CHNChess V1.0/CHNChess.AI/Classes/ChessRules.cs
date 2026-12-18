using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//

namespace CHNChess.AI
{
    /// <summary>
    /// 规则类
    /// </summary>
    public class ChessRules
    {
        /// <summary>
        /// 判断某个棋子是否是指定阵营的棋子
        /// </summary>
        /// <param name="iTeam">指定阵营</param>
        /// <param name="chess">需要判断的棋子</param>
        /// <returns>返回（true: 是阵营的棋子，false:不是阵营的棋子）</returns>
        public static bool ValidChessIsTeam(Team iTeam, Chess chess)
        {
            //如果指定阵营为红方
            if (iTeam == Team.Red)
            {
                //需要判断的棋子为黑方棋子或空位，则不是指定阵营的棋子
                if (chess == Chess.BlackJiang || chess == Chess.BlackShi || chess == Chess.BlackXiang || chess == Chess.BlackJv || chess == Chess.BlackMa || chess == Chess.BlackPao || chess == Chess.BlackZu || chess == Chess.NoneChess)
                {
                    return false;
                }
                return true;
            }
            //如果指定阵营为黑方
            else
            {
                //如果需要判断的棋子为红方棋子或空位，则不是指定阵营的棋子
                if (chess == Chess.RedShuai || chess == Chess.RedShi || chess == Chess.RedXiang || chess == Chess.RedJv || chess == Chess.RedMa || chess == Chess.RedPao || chess == Chess.RedBing || chess == Chess.NoneChess)
                {
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// 判断某个阵营是否胜利
        /// </summary>
        /// <param name="iTeam">指定阵营</param>
        /// <returns>返回（true: 阵营胜利，false:阵营没有胜利）</returns>
        public static bool ValidTeamIsWin(Team iTeam)
        {
            //根据指定阵营，确定对手的老将的枚举值（如：玩家执红，则对手老将为黑将）
            Chess otherJiang = Chess.BlackJiang;
            if (iTeam == Team.Black)
            {
                otherJiang = Chess.RedShuai;
            }

            //扫描棋盘找出对手老将所在位置
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    //如果某个坐标值与对方老将的枚举值一致，则说明对方老将健在，说明没有赢
                    if (ChessBoard.arrChessBoard[i, j] == otherJiang)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 判断老将在指定坐标位置是否被将军
        /// </summary>
        /// <param name="x">坐标X</param>
        /// <param name="y">坐标Y</param>
        /// <returns>返回（true: 被将军，false:没有被将军）</returns>
        public static bool ValidJiangIsDanger(int x, int y)
        {
            bool isJiangJun = false;
            //如果某个位置棋子为红帅
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedShuai)
            {
                //获取棋盘上所有位置点
                for (int m = 1; m <= 9; m++)
                {
                    for (int n = 1; n <= 10; n++)
                    {
                        Point startPoint = new Point();//红帅位置
                        Point endPoint = new Point();//棋盘上的位置点
                        startPoint.X = x;
                        startPoint.Y = y;
                        endPoint.X = m;
                        endPoint.Y = n;

                        //假设红帅是车
                        ChessBoard.arrChessBoard[x, y] = Chess.RedJv;
                        //是否可以移动，移动到的位置是否是对方的黑车或黑将，如果是，则说明红帅被对方的黑车或黑将将军
                        if (ValidAllowMove(startPoint, endPoint) && (ChessBoard.arrChessBoard[m, n] == Chess.BlackJv || ChessBoard.arrChessBoard[m, n] == Chess.BlackJiang))
                        {
                            isJiangJun = true;
                        }

                        //假设红帅是炮
                        ChessBoard.arrChessBoard[x, y] = Chess.RedPao;
                        //是否可以移动，移动到的位置是否是对方的黑炮 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.BlackPao)
                        {
                            isJiangJun = true;
                        }

                        //假设红帅是马
                        ChessBoard.arrChessBoard[x, y] = Chess.RedMa;
                        //是否可以移动，移动到的位置是否是对方的黑马 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.BlackMa)
                        {
                            isJiangJun = true;
                        }

                        //假设红帅是兵
                        ChessBoard.arrChessBoard[x, y] = Chess.RedBing;
                        //是否可以移动，移动到的位置是否是对方的黑卒 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.BlackZu)
                        {
                            isJiangJun = true;
                        }

                        //还原原来的红帅
                        ChessBoard.arrChessBoard[x, y] = Chess.RedShuai;

                    }
                }
            }
            //如果某个位置棋子为黑将
            else if (ChessBoard.arrChessBoard[x, y] == Chess.BlackJiang)
            {
                //获取棋盘上所有位置点
                for (int m = 1; m <= 9; m++)
                {
                    for (int n = 1; n <= 10; n++)
                    {
                        Point startPoint = new Point();//黑将位置
                        Point endPoint = new Point();//棋盘上的位置点
                        startPoint.X = x;
                        startPoint.Y = y;
                        endPoint.X = m;
                        endPoint.Y = n;

                        //假设黑将是车
                        ChessBoard.arrChessBoard[x, y] = Chess.BlackJv;
                        //是否可以移动，移动到的位置是否是对方的红车或红帅，如果是，则说明黑将被对方的红车或红帅将军
                        if (ValidAllowMove(startPoint, endPoint) && (ChessBoard.arrChessBoard[m, n] == Chess.RedJv || ChessBoard.arrChessBoard[m, n] == Chess.RedShuai))
                        {
                            isJiangJun = true;
                        }

                        //假设黑将是炮
                        ChessBoard.arrChessBoard[x, y] = Chess.BlackPao;
                        //是否可以移动，移动到的位置是否是对方的黑炮 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.RedPao)
                        {
                            isJiangJun = true;
                        }

                        //假设黑将是马
                        ChessBoard.arrChessBoard[x, y] = Chess.BlackMa;
                        //是否可以移动，移动到的位置是否是对方的黑马 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.RedMa)
                        {
                            isJiangJun = true;
                        }

                        //假设黑将是兵
                        ChessBoard.arrChessBoard[x, y] = Chess.BlackZu;
                        //是否可以移动，移动到的位置是否是对方的黑卒 ......
                        if (ValidAllowMove(startPoint, endPoint) && ChessBoard.arrChessBoard[m, n] == Chess.RedBing)
                        {
                            isJiangJun = true;
                        }

                        //还原原来的黑将
                        ChessBoard.arrChessBoard[x, y] = Chess.BlackJiang;
                    }
                }
            }
            return isJiangJun;
        }

        /// <summary>
        /// 判断指定坐标是否为空位
        /// </summary>
        /// <param name="x">坐标X</param>
        /// <param name="y">坐标Y</param>
        /// <returns>返回（true: 是空位，false:不是空位）</returns>
        public static bool ValidNoneChess(int x, int y)
        {
            //该位置的棋子不是空位，则说明不是空位
            if (ChessBoard.arrChessBoard[x, y] != Chess.NoneChess)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 判断某个棋子是否可以移动
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以移动，false:不能移动）</returns>
        public static bool ValidAllowMove(Point selectPoint, Point downPoint)
        {
            //如果选择的棋子不是空位
            if (!ValidNoneChess(selectPoint.X, selectPoint.Y))
            {
                switch (ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y])
                {
                    case (Chess.RedShuai):
                    case (Chess.BlackJiang):
                        return JiangMoveRule(selectPoint, downPoint);//将
                    case (Chess.RedShi):
                    case (Chess.BlackShi):
                        return ShiMoveRule(selectPoint, downPoint);//士
                    case (Chess.RedXiang):
                    case (Chess.BlackXiang):
                        return XiangMoveRule(selectPoint, downPoint);//相
                    case (Chess.RedJv):
                    case (Chess.BlackJv):
                        return JvMoveRule(selectPoint, downPoint);//车
                    case (Chess.RedMa):
                    case (Chess.BlackMa):
                        return MaMoveRule(selectPoint, downPoint);//马
                    case (Chess.RedPao):
                    case (Chess.BlackPao):
                        return PaoMoveRule(selectPoint, downPoint);//炮
                    case (Chess.RedBing):
                    case (Chess.BlackZu):
                        return BingMoveRule(selectPoint, downPoint);//兵
                }
            }
            return false;
        }

        /// <summary>
        /// 车移动规则（判断某个位置是否可以按照车的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool JvMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                if (downPoint.X != selectPoint.X && downPoint.Y == selectPoint.Y)//左右方向移动
                {
                    if (selectPoint.X < downPoint.X)
                    {
                        //如果落子点大于棋子点坐标值，说明棋子向右移动，遍历查看棋子移动中间是否有棋子
                        for (int i = selectPoint.X + 1; i < downPoint.X; i++)
                        {
                            //如果某个坐标点不是空位，则说明有棋子，则不能移动
                            if (!ValidNoneChess(i, selectPoint.Y))
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        //检查向左移动
                        for (int i = selectPoint.X - 1; i > downPoint.X; i--)
                        {
                            if (!ValidNoneChess(i, selectPoint.Y))
                            {
                                return false;
                            }
                        }
                    }
                    return true;
                }
                else if (downPoint.X == selectPoint.X && downPoint.Y != selectPoint.Y)//上下方向移动
                {
                    if (selectPoint.Y < downPoint.Y)
                    {
                        //检查向下移动
                        for (int j = selectPoint.Y + 1; j < downPoint.Y; j++)
                        {
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        //检查向上移动
                        for (int j = selectPoint.Y - 1; j > downPoint.Y; j--)
                        {
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                return false;
                            }
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 马移动规则（判断某个位置是否可以按照马的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool MaMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                if ((downPoint.Y == selectPoint.Y - 2) && (downPoint.X == selectPoint.X + 1 || downPoint.X == selectPoint.X - 1))//右上或左上移动,上进二
                {
                    //检查向上移动时，如果马腿位置没有棋子，则可以移动
                    if (ValidNoneChess(selectPoint.X, selectPoint.Y - 1))
                    {
                        return true;
                    }
                }
                else if ((downPoint.Y == selectPoint.Y + 2) && (downPoint.X == selectPoint.X + 1 || downPoint.X == selectPoint.X - 1))//右下或左下移动，下进二
                {
                    //检查马腿
                    if (ValidNoneChess(selectPoint.X, selectPoint.Y + 1))
                    {
                        return true;
                    }
                }
                else if ((downPoint.X == selectPoint.X - 2) && (downPoint.Y == selectPoint.Y + 1 || downPoint.Y == selectPoint.Y - 1))//左下或左上移动，左进二
                {
                    //检查马腿
                    if (ValidNoneChess(selectPoint.X - 1, selectPoint.Y))
                    {
                        return true;
                    }
                }
                else if ((downPoint.X == selectPoint.X + 2) && (downPoint.Y == selectPoint.Y + 1 || downPoint.Y == selectPoint.Y - 1))//右下或右上移动，右进二
                {
                    //检查马腿
                    if (ValidNoneChess(selectPoint.X + 1, selectPoint.Y))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 炮移动规则（判断某个位置是否可以按照炮的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool PaoMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                int footPlate = -1;//踏板个数
                if (downPoint.X != selectPoint.X && downPoint.Y == selectPoint.Y)//左右方向移动
                {
                    footPlate = 0;
                    if (downPoint.X > selectPoint.X)
                    {
                        //如果落子点大于棋子点坐标值，说明棋子向右移动，遍历查看棋子移动中间是否有棋子
                        for (int i = selectPoint.X + 1; i < downPoint.X; i++)
                        {
                            //如果某个坐标点不是空位，则说明有棋子，则踏板数加一个
                            if (!ValidNoneChess(i, selectPoint.Y))
                            {
                                footPlate++;
                            }
                        }
                    }
                    else
                    {
                        //检查向左移动
                        for (int i = selectPoint.X - 1; i > downPoint.X; i--)
                        {
                            if (!ValidNoneChess(i, selectPoint.Y))
                            {
                                footPlate++;
                            }
                        }
                    }
                }
                else if (downPoint.X == selectPoint.X && downPoint.Y != selectPoint.Y)//上下方向移动
                {
                    footPlate = 0;
                    if (downPoint.Y > selectPoint.Y)
                    {
                        //检查向下移动
                        for (int j = selectPoint.Y + 1; j < downPoint.Y; j++)
                        {
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                footPlate++;
                            }
                        }
                    }
                    else
                    {
                        //检查向上移动
                        for (int j = selectPoint.Y - 1; j > downPoint.Y; j--)
                        {
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                footPlate++;
                            }
                        }
                    }
                }

                //如果踏板数仅且只有一个，并且目标位置的棋子为对手棋子，并且目标位置不是空位，则可以吃掉
                if (footPlate == 1 && selectTeam != downTeam && downChess != Chess.NoneChess)//落子阵营与选择子阵营不同即为对手棋子
                {
                    return true;
                }
                //如果没有踏板，并且目标位置是空位，则可以移动
                else if (footPlate == 0 && ValidNoneChess(downPoint.X, downPoint.Y))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 将移动规则（判断某个位置是否可以按照将的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool JiangMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                //九宫格内移动
                if (selectPoint.Y >= 8)
                {
                    //获取当前将位置,如果大于等于8则说明在下九宫格,判断落子是否在九宫格内
                    if ((downPoint.Y == 8 || downPoint.Y == 9 || downPoint.Y == 10) && (downPoint.X == 4 || downPoint.X == 5 || downPoint.X == 6))
                    {
                        //判断落子移动是否只有一格
                        if ((downPoint.Y == selectPoint.Y) && (downPoint.X == selectPoint.X - 1 || downPoint.X == selectPoint.X + 1))//左右移动一格
                        {
                            return true;
                        }
                        else if ((downPoint.X == selectPoint.X) && (downPoint.Y == selectPoint.Y - 1 || downPoint.Y == selectPoint.Y + 1))//上下移动一格
                        {
                            return true;
                        }
                    }
                }
                else if (selectPoint.Y <= 3)
                {
                    //获取当前将位置,如果小于3则说明在上九宫格,判断落子是否在九宫格内
                    if ((downPoint.Y == 1 || downPoint.Y == 2 || downPoint.Y == 3) && (downPoint.X == 4 || downPoint.X == 5 || downPoint.X == 6))
                    {
                        //判断落子移动是否只有一格
                        if ((downPoint.Y == selectPoint.Y) && (downPoint.X == selectPoint.X - 1 || downPoint.X == selectPoint.X + 1))//左右移动一格
                        {
                            return true;
                        }
                        else if ((downPoint.X == selectPoint.X) && (downPoint.Y == selectPoint.Y - 1 || downPoint.Y == selectPoint.Y + 1))//上下移动一格
                        {
                            return true;
                        }
                    }
                }

                //将帅对脸移动
                //根据选择子阵营，确定对手的老将的枚举值（如：选择子为红方阵营，则对手老将为黑将）
                Chess otherJiang = Chess.BlackJiang;
                if (selectTeam == Team.Black)
                {
                    otherJiang = Chess.RedShuai;
                }

                //扫描棋盘找出对手老将所在位置
                Point point = new Point();
                for (int i = 1; i <= 9; i++)
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        //如果某个坐标值与对方老将的枚举值一致，则把位置记录在Point中
                        if (ChessBoard.arrChessBoard[i, j] == otherJiang)
                        {
                            point.X = i;
                            point.Y = j;
                            break;
                        }
                    }
                }

                //如果落子点为对方老将所在位置，且与我方将对脸,则只要中间没棋子就可以移动
                if (downPoint.X == point.X && downPoint.Y == point.Y && selectPoint.X == point.X)
                {
                    if (selectPoint.Y < downPoint.Y)
                    {
                        //如果落子点大于棋子点坐标值，说明棋子向下移动，遍历查看棋子移动中间是否有棋子
                        for (int j = selectPoint.Y + 1; j < downPoint.Y; j++)
                        {
                            //如果某个坐标点不是空位，则说明有棋子，则不能移动
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                return false;
                            }
                        }
                    }
                    else
                    {
                        //检查向上移动
                        for (int j = selectPoint.Y - 1; j > downPoint.Y; j--)
                        {
                            if (!ValidNoneChess(selectPoint.X, j))
                            {
                                return false;
                            }
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 士移动规则（判断某个位置是否可以按照士的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool ShiMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                if (selectPoint.Y >= 8)
                {
                    //获取当前士位置,如果大于等于8则说明在下九宫格,判断落子是否在九宫格内
                    if ((downPoint.Y == 8 || downPoint.Y == 9 || downPoint.Y == 10) && (downPoint.X == 4 || downPoint.X == 5 || downPoint.X == 6))
                    {
                        //判断落子是否为：左上一格，右下一格，右上一格，左下一格
                        if ((downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y - 1) || (downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y + 1) || (downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y - 1) || (downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y + 1))
                        {
                            return true;
                        }
                    }
                }
                else if (selectPoint.Y <= 3)
                {
                    //获取当前士位置,如果小于3则说明在上九宫格,判断落子是否在九宫格内
                    if ((downPoint.Y == 1 || downPoint.Y == 2 || downPoint.Y == 3) && (downPoint.X == 4 || downPoint.X == 5 || downPoint.X == 6))
                    {
                        //判断落子是否为：左上一格，右下一格，右上一格，左下一格
                        if ((downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y - 1) || (downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y + 1) || (downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y - 1) || (downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y + 1))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 相移动规则（判断某个位置是否可以按照相的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool XiangMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                if (selectPoint.Y >= 6)
                {
                    //获取当前相位置,如果大于等于6则说明在河界下，并且不能落子到河界上部
                    if (downPoint.Y == 1 || downPoint.Y == 2 || downPoint.Y == 3 || downPoint.Y == 4 || downPoint.Y == 5)
                    {
                        return false;
                    }
                }
                else if (selectPoint.Y <= 5)
                {
                    //获取当前相位置,如果小于等于5则说明在河界上，并且不能落子到河界下部
                    if (downPoint.Y == 6 || downPoint.Y == 7 || downPoint.Y == 8 || downPoint.Y == 9 || downPoint.Y == 10)
                    {
                        return false;
                    }
                }

                //相走田，除此之外都不可以移动
                if ((downPoint.X == selectPoint.X - 2) && (downPoint.Y == selectPoint.Y - 2))//左上移动
                {
                    //相眼位置如果是空位没有棋子，则可以移动
                    if (ValidNoneChess(selectPoint.X - 1, selectPoint.Y - 1))
                    {
                        return true;
                    }
                }
                else if ((downPoint.X == selectPoint.X + 2) && (downPoint.Y == selectPoint.Y - 2))//右上移动
                {
                    //检查相眼
                    if (ValidNoneChess(selectPoint.X + 1, selectPoint.Y - 1))
                    {
                        return true;
                    }
                }
                else if ((downPoint.X == selectPoint.X - 2) && (downPoint.Y == selectPoint.Y + 2))//左下移动
                {
                    //检查相眼
                    if (ValidNoneChess(selectPoint.X - 1, selectPoint.Y + 1))
                    {
                        return true;
                    }
                }
                else if ((downPoint.X == selectPoint.X + 2) && (downPoint.Y == selectPoint.Y + 2))//右下移动
                {
                    //检查相眼
                    if (ValidNoneChess(selectPoint.X + 1, selectPoint.Y + 1))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 兵移动规则（判断某个位置是否可以按照兵的规则让选择的棋子落下）
        /// </summary>
        /// <param name="selectPoint">选择的棋子坐标点</param>
        /// <param name="downPoint">落下的棋子坐标点</param>
        /// <returns>返回（true: 可以落子，false:不能落子）</returns>
        public static bool BingMoveRule(Point selectPoint, Point downPoint)
        {
            //获取棋子信息
            Chess selectChess = ChessBoard.arrChessBoard[selectPoint.X, selectPoint.Y];//起始棋子
            Team selectTeam = ChessMan.TeamOfChess(selectChess);//选择方阵营
            Chess downChess = ChessBoard.arrChessBoard[downPoint.X, downPoint.Y];//落子棋子
            Team downTeam = ChessMan.TeamOfChess(downChess);//落子方阵营

            //如果落棋子点不是选择的棋子的阵营，则可以移动
            if (!ChessRules.ValidChessIsTeam(selectTeam, downChess))
            {
                //根据选择子阵营，确定对手的老将的枚举值（如：选择子为红方阵营，则对手老将为黑将）
                Chess otherJiang = Chess.BlackJiang;
                if (selectTeam == Team.Black)
                {
                    otherJiang = Chess.RedShuai;
                }

                //扫描棋盘找出对手老将所在位置
                Point point = new Point();
                for (int i = 1; i <= 9; i++)
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        //如果某个坐标值与对方老将的枚举值一致，则把位置记录在Point中
                        if (ChessBoard.arrChessBoard[i, j] == otherJiang)
                        {
                            point.X = i;
                            point.Y = j;
                            break;
                        }
                    }
                }

                //如果对方老将所在位置为河界上部
                if (point.Y <= 3)
                {
                    //获取当前兵位置,如果大于等于6则说明在河界下部，这说明兵未过河
                    if (selectPoint.Y >= 6)
                    {
                        //未过河只能向前走
                        if ((downPoint.Y == selectPoint.Y - 1) && (downPoint.X == selectPoint.X))
                        {
                            return true;
                        }
                    }
                    else if (selectPoint.Y <= 5)
                    {
                        //过河可以向右向左向前，但不能后退
                        if ((downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y) || (downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y) || (downPoint.X == selectPoint.X && downPoint.Y == selectPoint.Y - 1))
                        {
                            return true;
                        }
                    }
                }
                //如果对方老将所在位置为河界下部
                else if (point.Y >= 8)
                {
                    //获取当前兵位置,如果小于等于5则说明在河界上部，这说明兵未过河
                    if (selectPoint.Y <= 5)
                    {
                        //未过河只能向前走
                        if ((downPoint.Y == selectPoint.Y + 1) && (downPoint.X == selectPoint.X))
                        {
                            return true;
                        }
                    }
                    else if (selectPoint.Y >= 6)
                    {
                        //过河可以向右向左向前，但不能后退
                        if ((downPoint.X == selectPoint.X + 1 && downPoint.Y == selectPoint.Y) || (downPoint.X == selectPoint.X - 1 && downPoint.Y == selectPoint.Y) || (downPoint.X == selectPoint.X && downPoint.Y == selectPoint.Y + 1))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}