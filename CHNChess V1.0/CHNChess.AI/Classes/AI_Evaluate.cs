using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//

namespace CHNChess.AI
{
    /// <summary>
    /// 局面估值类
    /// </summary>
    public class AI_Evaluate
    {
        //棋子的子力价值
        //按照：空，将， 士， 象， 马， 车， 炮， 卒
        private int[] basicValues = new int[15] { 0, 10000, 250, 250, 350, 500, 350, 80, 10000, 250, 250, 350, 500, 350, 80 };

        //棋子的机动性价值
        //按照：空，将， 士， 象， 马， 车， 炮， 卒
        private int[] mobilityValues = new int[15] { 0, 0, 1, 1, 12, 6, 6, 15, 0, 1, 1, 12, 6, 6, 15 };

        //棋子的位置价值
        //将棋子所在的位置的价值
        private int[,] R_JiangValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0, -9, -9, -9,  0,  0,  0,  0 },
            { 0,  0,  0,  0, -8, -8, -8,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  1,  5,  1,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_JiangValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  1,  5,  1,  0,  0,  0,  0 },
            { 0,  0,  0,  0, -8, -8, -8,  0,  0,  0,  0 },
            { 0,  0,  0,  0, -9, -9, -9,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        //士棋子所在的位置的价值
        private int[,] R_ShiValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  3,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_ShiValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  3,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        //相棋子所在的位置的价值
        private int[,] R_XiangValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0, -2,  0,  0,  0,  3,  0,  0,  0, -2,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_XiangValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0, -2,  0,  0,  0,  3,  0,  0,  0, -2,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        //马棋子所在的位置的价值
        private int[,] R_MaValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  2,  2,  2,  8,  2,  8,  2,  2,  2,  0 },
            { 0,  2,  8, 15,  9,  6,  9, 15,  8,  2,  0 },
            { 0,  4, 10, 11, 15, 11, 15, 11, 10,  4,  0 },
            { 0,  5, 20, 12, 19, 12, 19, 12, 20,  5,  0 },
            { 0,  2, 12, 11, 15, 16, 15, 11, 12,  2,  0 },
            { 0,  2, 10, 13, 14, 15, 14, 13, 10,  2,  0 },
            { 0,  4,  6, 10,  7, 10,  7, 10,  6,  4,  0 },
            { 0,  5,  4,  6,  7,  4,  7,  6,  4,  5,  0 },
            { 0, -3,  2,  4,  5,-10,  5,  4,  2, -3,  0 },
            { 0,  0, -3,  2,  0,  2,  0,  2, -3,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_MaValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0, -3,  2,  0,  2,  0,  2, -3,  0,  0 },
            { 0, -3,  2,  4,  5,-10,  5,  4,  2, -3,  0 },
            { 0,  5,  4,  6,  7,  4,  7,  6,  4,  5,  0 },
            { 0,  4,  6, 10,  7, 10,  7, 10,  6,  4,  0 },
            { 0,  2, 10, 13, 14, 15, 14, 13, 10,  2,  0 },
            { 0,  2, 12, 11, 15, 16, 15, 11, 12,  2,  0 },
            { 0,  5, 20, 12, 19, 12, 19, 12, 20,  5,  0 },
            { 0,  4, 10, 11, 15, 11, 15, 11, 10,  4,  0 },
            { 0,  2,  8, 15,  9,  6,  9, 15,  8,  2,  0 },
            { 0,  2,  2,  2,  8,  2,  8,  2,  2,  2,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        //车棋子所在的位置的价值
        private int[,] R_JvValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  6,  8,  7, 13, 14, 13,  7,  8,  6,  0 },
            { 0,  6, 12,  9, 16, 33, 16,  9, 12,  6,  0 },
            { 0,  6,  8,  7, 14, 16, 14,  7,  8,  6,  0 },
            { 0,  6, 13, 13, 16, 16, 16, 13, 13,  6,  0 },
            { 0,  8, 11, 11, 14, 15, 14, 11, 11,  8,  0 },
            { 0,  8, 12, 12, 14, 15, 14, 12, 12,  8,  0 },
            { 0,  4,  9,  4, 12, 14, 12,  4,  9,  4,  0 },
            { 0, -2,  8,  4, 12, 12, 12,  4,  8, -2,  0 },
            { 0,  5,  8,  6, 12,  0, 12,  6,  8,  5,  0 },
            { 0, -6,  6,  4, 12,  0, 12,  4,  6, -6,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_JvValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0, -6,  6,  4, 12,  0, 12,  4,  6, -6,  0 },
            { 0,  5,  8,  6, 12,  0, 12,  6,  8,  5,  0 },
            { 0, -2,  8,  4, 12, 12, 12,  4,  8, -2,  0 },
            { 0,  4,  9,  4, 12, 14, 12,  4,  9,  4,  0 },
            { 0,  8, 12, 12, 14, 15, 14, 12, 12,  8,  0 },
            { 0,  8, 11, 11, 14, 15, 14, 11, 11,  8,  0 },
            { 0,  6, 13, 13, 16, 16, 16, 13, 13,  6,  0 },
            { 0,  6,  8,  7, 14, 16, 14,  7,  8,  6,  0 },
            { 0,  6, 12,  9, 16, 33, 16,  9, 12,  6,  0 },
            { 0,  6,  8,  7, 13, 14, 13,  7,  8,  6,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        //炮棋子所在的位置的价值
        private int[,] R_PaoValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  4,  4,  0, -5, -6, -5,  0,  4,  4,  0 },
            { 0,  2,  2,  0, -4, -7, -4,  0,  2,  2,  0 },
            { 0,  1,  1,  0, -5, -4, -5,  0,  1,  1,  0 },
            { 0,  0,  3,  3,  2,  4,  2,  3,  3,  0,  0 },
            { 0,  0,  0,  0,  0,  4,  0,  0,  0,  0,  0 },
            { 0, -1,  0,  3,  0,  4,  0,  3,  0, -1,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  1,  0,  4,  3,  5,  3,  4,  0,  1,  0 },
            { 0,  0,  1,  2,  2,  2,  2,  2,  1,  0,  0 },
            { 0,  0,  0,  1,  3,  3,  3,  1,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
        };
        private int[,] B_PaoValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  1,  3,  3,  3,  1,  0,  0,  0 },
            { 0,  0,  1,  2,  2,  2,  2,  2,  1,  0,  0 },
            { 0,  1,  0,  4,  3,  5,  3,  4,  0,  1,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0, -1,  0,  3,  0,  4,  0,  3,  0, -1,  0 },
            { 0,  0,  0,  0,  0,  4,  0,  0,  0,  0,  0 },
            { 0,  0,  3,  3,  2,  4,  2,  3,  3,  0,  0 },
            { 0,  1,  1,  0, -5, -4, -5,  0,  1,  1,  0 },
            { 0,  2,  2,  0, -4, -7, -4,  0,  2,  2,  0 },
            { 0,  4,  4,  0, -5, -6, -5,  0,  4,  4,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
        };

        //兵棋子所在的位置的价值
        private int[,] R_BingValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  2,  4,  2,  0,  0,  0,  0 },
            { 0, 20, 30, 50, 65, 70, 65, 50, 30, 20,  0 },
            { 0, 20, 30, 45, 55, 55, 55, 45, 30, 20,  0 },
            { 0, 20, 27, 30, 40, 42, 40, 30, 27, 20,  0 },
            { 0, 10, 18, 22, 35, 40, 35, 22, 18, 10,  0 },
            { 0,  3,  0,  4,  0,  7,  0,  4,  0,  3,  0 },
            { 0, -2,  0, -2,  0,  6,  0, -2,  0, -2,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
         };
        private int[,] B_BingValues = new int[12, 11]
        {
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
            { 0, -2,  0, -2,  0,  6,  0, -2,  0, -2,  0 },
            { 0,  3,  0,  4,  0,  7,  0,  4,  0,  3,  0 },
            { 0, 10, 18, 22, 35, 40, 35, 22, 18, 10,  0 },
            { 0, 20, 27, 30, 40, 42, 40, 30, 27, 20,  0 },
            { 0, 20, 30, 45, 55, 55, 55, 45, 30, 20,  0 },
            { 0, 20, 30, 50, 65, 70, 65, 50, 30, 20,  0 },
            { 0,  0,  0,  0,  2,  4,  2,  0,  0,  0,  0 },
            { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 }
         };

        /// <summary>
        /// 为每个棋子返回所在的位置价值
        /// </summary>
        /// <param name="x">坐标X</param>
        /// <param name="y">坐标Y</param>
        /// <returns>返回：指定位置棋子的位置价值</returns>
        private int GetPostionValues(int x, int y)
        {
            //红帅
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedShuai)
            {
                return R_JiangValues[y, x];
            }
            //黑将
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackJiang)
            {
                return B_JiangValues[y, x];
            }

            //红士
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedShi)
            {
                return R_ShiValues[y, x];
            }
            //黑士
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackShi)
            {
                return B_ShiValues[y, x];
            }

            //红相
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedXiang)
            {
                return R_XiangValues[y, x];
            }
            //黑象
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackXiang)
            {
                return B_XiangValues[y, x];
            }

            //红马
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedXiang)
            {
                return R_MaValues[y, x];
            }
            //黑马
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackXiang)
            {
                return B_MaValues[y, x];
            }

            //红车
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedJv)
            {
                return R_JvValues[y, x];
            }
            //黑车
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackJv)
            {
                return B_JvValues[y, x];
            }

            //红炮
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedPao)
            {
                return R_PaoValues[y, x];
            }
            //黑炮
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackPao)
            {
                return B_PaoValues[y, x];
            }

            //红兵
            if (ChessBoard.arrChessBoard[x, y] == Chess.RedBing)
            {
                return R_BingValues[y, x];
            }
            //黑卒
            if (ChessBoard.arrChessBoard[x, y] == Chess.BlackZu)
            {
                return B_BingValues[y, x];
            }

            return 0;
        }

        /// <summary>
        /// 返回指定阵营当前棋面估值
        /// </summary>
        /// <param name="iTeam">指定阵营</param>
        /// <returns>返回：指定阵营当前棋面估值</returns>
        public int Eveluate(Team iTeam)
        {
            //红方棋子总价值
            int redChessValue = 0;
            //黑方棋子总价值
            int blackChessValue = 0;

            //遍历棋盘，获取每个位置棋子情况
            for (int x = 1; x <= 9; x++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    //如果某个位置不是空位
                    if (ChessBoard.arrChessBoard[x, y] != Chess.NoneChess)
                    {
                        //棋盘上棋子ID
                        int chessID = (int)ChessBoard.arrChessBoard[x, y];
                        //棋盘上棋子所在阵营
                        Team chessTeam = ChessMan.TeamOfChess(ChessBoard.arrChessBoard[x, y]);


                        //----------------------------基础价值----------------------------------------

                        //统计棋盘中所有红色棋子基础价值
                        if (chessTeam == Team.Red)
                        {
                            redChessValue += basicValues[chessID];
                        }
                        //统计棋盘中所有黑色棋子基础价值
                        else if (chessTeam == Team.Black)
                        {
                            blackChessValue += basicValues[chessID];
                        }


                        //----------------------------位置价值----------------------------------------

                        //统计棋盘中所有红色棋子位置价值
                        if (chessTeam == Team.Red)
                        {
                            redChessValue += GetPostionValues(x, y);
                        }
                        //统计棋盘中所有黑色棋子位置价值
                        else if (chessTeam == Team.Black)
                        {
                            blackChessValue += GetPostionValues(x, y);
                        }


                        //------------------------------关联价值----------------------------------------

                        //坐标点被保护次数
                        int[,] guardPoint = new int[11, 12];
                        //坐标点被攻击次数
                        int[,] attackPoint = new int[11, 12];

                        //遍历棋盘，获取每个结束位置棋子攻击、保护情况
                        for (int i = 1; i <= 9; i++)
                        {
                            for (int j = 1; j <= 10; j++)
                            {
                                //移动点坐标
                                Point startPoint = new Point();
                                startPoint.X = x;
                                startPoint.Y = y;
                                Point endPoint = new Point();
                                endPoint.X = i;
                                endPoint.Y = j;

                                //如果棋子允许移动（开始位置的棋子可以从开始位置移动到结束位置）
                                if (ChessRules.ValidAllowMove(startPoint, endPoint))
                                {
                                    //落子点棋子ID
                                    int endChessID = (int)ChessBoard.arrChessBoard[i, j];
                                    //落子点棋子所在阵营
                                    Team endChessTeam = ChessMan.TeamOfChess(ChessBoard.arrChessBoard[i, j]);

                                    //结束点为空，则起始点棋子机动性增加
                                    if (ChessBoard.arrChessBoard[i, j] == Chess.NoneChess)
                                    {
                                        //统计棋盘中所有红色棋子机动性价值【机动性价值】
                                        if (chessTeam == Team.Red)
                                        {
                                            redChessValue += mobilityValues[chessID];
                                        }
                                        //统计棋盘中所有黑色棋子机动性价值【机动性价值】
                                        else if (chessTeam == Team.Black)
                                        {
                                            blackChessValue += mobilityValues[chessID];
                                        }
                                    }
                                    else
                                    {
                                        //结束点为我方阵营，则结束点被保护
                                        if (chessTeam == endChessTeam)
                                        {
                                            //结束点被保护次数增加【计数目的是计算攻击、保护关系价值】
                                            guardPoint[i, j]++;
                                        }
                                        //结束点为对方阵营，则结束点被攻击
                                        if (chessTeam != endChessTeam)
                                        {
                                            //结束点被攻击次数增加【计数目的是计算攻击、保护关系价值】
                                            attackPoint[i, j]++;

                                            //结束点被威胁的棋子加上相应威胁的分值
                                            attackPoint[i, j] += (30 + (basicValues[endChessID] - basicValues[chessID]) / 10) / 10;
                                        }
                                    }
                                }
                            }
                        }

                        //遍历棋盘，获取棋盘上棋子被攻击和保护的关系价值
                        for (int m = 1; m <= 9; m++)
                        {
                            for (int n = 1; n <= 10; n++)
                            {
                                //位置点棋子ID
                                int pointChessID = (int)ChessBoard.arrChessBoard[m, n];
                                //位置点棋子所在阵营
                                Team pointChessTeam = ChessMan.TeamOfChess(ChessBoard.arrChessBoard[m, n]);
                                //位置点棋子攻击、保护关联的基础价值
                                int relationValue = basicValues[pointChessID] / 16;

                                //**************************统计所有红色棋子攻击、保护关联价值********************************
                                if (pointChessTeam == Team.Red)
                                {
                                    //如果红色棋子被攻击（当前位置红色棋子被攻击次数大于0,则说明被攻击）
                                    if (attackPoint[m, n] > 0)
                                    {
                                        //如果轮到红色棋子走棋（如果该方法统计的是我方阵营的局面估值，则说明轮到我方走棋）
                                        if (iTeam == Team.Red)
                                        {
                                            //如果被攻击的是红方的老将
                                            if (ChessBoard.arrChessBoard[m, n] == Chess.RedShuai)
                                            {
                                                redChessValue -= 20;//因为轮到红方走，则为单纯将军，没有将死
                                            }
                                            //如果被攻击的是红方的普通棋子
                                            else
                                            {
                                                redChessValue -= relationValue * 2;//被攻击减去2倍关联价值

                                                //如果红方棋子被保护（当前位置红色棋子被保护次数大于0,则说明被攻击）
                                                if (guardPoint[m, n] > 0)
                                                {
                                                    redChessValue += relationValue; //被攻击的棋子同时被保护，则被保护加上1倍关联价值
                                                }
                                            }
                                        }
                                        //如果轮到黑色棋子走棋
                                        else if (iTeam == Team.Black)
                                        {
                                            //如果被攻击的是红方的老将
                                            if (ChessBoard.arrChessBoard[m, n] == Chess.RedShuai)
                                            {
                                                redChessValue -= 20000;//因为轮到黑方走，则将被将死
                                            }
                                            //如果被攻击的是红方的普通棋子
                                            else
                                            {
                                                redChessValue -= relationValue * 10;//被攻击减去10倍关联价值 (因为红方棋子危险程度高)

                                                //如果红方棋子被保护
                                                if (guardPoint[m, n] > 0)
                                                {
                                                    redChessValue += relationValue * 9;//被攻击的棋子同时被保护，则被保护加上9倍关联价值
                                                }
                                            }
                                        }

                                        //被威胁的棋子加上一个威胁差，防止一个兵威胁一个被保护的車，而估值函数没有反映
                                        redChessValue -= attackPoint[m, n];
                                    }
                                    //如果红色棋子没有被攻击
                                    else
                                    {
                                        //如果被保护，则增加少量的分值
                                        if (guardPoint[m, n] > 0)
                                        {
                                            redChessValue += 5;
                                        }
                                    }
                                }
                                //**************************统计所有黑色棋子攻击、保护关联价值********************************
                                else if (pointChessTeam == Team.Black)
                                {
                                    //如果黑色棋子被攻击
                                    if (attackPoint[m, n] > 0)
                                    {
                                        //如果轮到黑色棋子走棋
                                        if (iTeam == Team.Black)
                                        {
                                            //如果被攻击的是黑方的老将
                                            if (ChessBoard.arrChessBoard[m, n] == Chess.BlackJiang)
                                            {
                                                blackChessValue -= 20;//因为轮到黑方走，则为单纯将军，没有将死
                                            }
                                            //如果被攻击的是黑方的普通棋子
                                            else
                                            {
                                                blackChessValue -= relationValue * 2;//被攻击减去2倍关联价值

                                                //如果黑方棋子被保护
                                                if (guardPoint[m, n] > 0)
                                                {
                                                    blackChessValue += relationValue; //被攻击的棋子同时被保护，则被保护加上1倍关联价值
                                                }
                                            }
                                        }
                                        //如果轮到红色棋子走棋
                                        else if (iTeam == Team.Red)
                                        {
                                            //如果被攻击的是黑方的老将
                                            if (ChessBoard.arrChessBoard[m, n] == Chess.BlackJiang)
                                            {
                                                blackChessValue -= 20000;//因为轮到红方走，则将被将死
                                            }
                                            //如果被攻击的是黑方的普通棋子
                                            else
                                            {
                                                blackChessValue -= relationValue * 10;//被攻击减去10倍关联价值 (因为黑方棋子危险程度高)

                                                //如果黑方棋子被保护
                                                if (guardPoint[m, n] > 0)
                                                {
                                                    blackChessValue += relationValue * 9;//被攻击的棋子同时被保护，则被保护加上9倍关联价值
                                                }
                                            }
                                        }

                                        //被威胁的棋子加上一个威胁差，防止一个兵威胁一个被保护的車，而估值函数没有反映
                                        blackChessValue -= attackPoint[m, n];
                                    }
                                    //如果黑色棋子没有被攻击
                                    else
                                    {
                                        //如果被保护，则增加少量的分值
                                        if (guardPoint[m, n] > 0)
                                        {
                                            blackChessValue += 5;
                                        }
                                    }
                                }
                            }
                        }


                        //----------------------------老将价值----------------------------------------
                        //如果指定位置的老将被将军
                        if (ChessRules.ValidJiangIsDanger(x, y))
                        {
                            //如果某个位置是红方老将
                            if (ChessBoard.arrChessBoard[x, y] == Chess.RedShuai)
                            {
                                //如果轮到黑方走
                                if (iTeam == Team.Black)
                                {
                                    //红方老将被将死，则黑方评估最大化
                                    blackChessValue = 20000;
                                }
                            }
                            //如果某个位置是黑方老将
                            else if (ChessBoard.arrChessBoard[x, y] == Chess.BlackJiang)
                            {
                                //如果轮到红方走
                                if (iTeam == Team.Red)
                                {
                                    //黑方老将被将死，则红方评估最大化
                                    redChessValue = 20000;
                                }
                            }
                        }
                    }
                }
            }

            //----------------------------------分阵营返回---------------------------------------

            //返回指定阵营当前棋面估值
            if (iTeam == Team.Red)
            {
                //返回红棋子估值
                return redChessValue - blackChessValue;
            }
            else
            {
                //返回黑棋子估值
                return blackChessValue - redChessValue;
            }
        }
    }
}