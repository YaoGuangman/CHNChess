using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//
using System.Resources;//

namespace CHNChess.AI
{
    /// <summary>
    /// 棋盘类
    /// </summary>
    public class ChessBoard
    {
        //创建绘图板
        private Graphics chessGraphics;
        //创建棋子
        private ChessMan chessMan;

        /// <summary>
        /// 棋盘数组[公开静态成员，便于类之间访问]
        /// </summary>
        public static Chess[,] arrChessBoard = new Chess[11, 12];

        /// <summary>
        /// 构造函数初始化新的绘图板
        /// </summary>
        /// <param name="graphics">GDI+</param>
        public ChessBoard(Graphics graphics)
        {
            //获取绘图板
            chessGraphics = graphics;

            //初始化棋子
            chessMan = new ChessMan(graphics);
        }

        /// <summary>
        /// 绘制一个标准棋盘
        /// </summary>
        /// <param name="mirrorChessMan">标示是否镜像绘制棋子</param>
        public void NewChessBoard(bool mirrorChessMan)
        {
            //将所有棋盘数组清空
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    arrChessBoard[i, j] = Chess.NoneChess;//空位
                }
            }

            //开局标准棋盘数组
            arrChessBoard[1, 1] = Chess.BlackJv;//黑车            
            arrChessBoard[2, 1] = Chess.BlackMa;//黑马          
            arrChessBoard[3, 1] = Chess.BlackXiang;//黑象            
            arrChessBoard[4, 1] = Chess.BlackShi;//黑士            
            arrChessBoard[5, 1] = Chess.BlackJiang;//黑将           
            arrChessBoard[6, 1] = Chess.BlackShi;//黑士           
            arrChessBoard[7, 1] = Chess.BlackXiang;//黑象           
            arrChessBoard[8, 1] = Chess.BlackMa;//黑马           
            arrChessBoard[9, 1] = Chess.BlackJv;//黑车           
            arrChessBoard[2, 3] = Chess.BlackPao;//黑炮           
            arrChessBoard[8, 3] = Chess.BlackPao;//黑炮          
            arrChessBoard[1, 4] = Chess.BlackZu;//黑卒           
            arrChessBoard[3, 4] = Chess.BlackZu;//黑卒          
            arrChessBoard[5, 4] = Chess.BlackZu;//黑卒          
            arrChessBoard[7, 4] = Chess.BlackZu;//黑卒         
            arrChessBoard[9, 4] = Chess.BlackZu;//黑卒          
            arrChessBoard[1, 10] = Chess.RedJv;//红车           
            arrChessBoard[2, 10] = Chess.RedMa;//红马           
            arrChessBoard[3, 10] = Chess.RedXiang;//红象          
            arrChessBoard[4, 10] = Chess.RedShi;//红仕           
            arrChessBoard[5, 10] = Chess.RedShuai;//红帅          
            arrChessBoard[6, 10] = Chess.RedShi;//红仕           
            arrChessBoard[7, 10] = Chess.RedXiang;//红象
            arrChessBoard[8, 10] = Chess.RedMa;//红马           
            arrChessBoard[9, 10] = Chess.RedJv;//红车
            arrChessBoard[2, 8] = Chess.RedPao;//红炮
            arrChessBoard[8, 8] = Chess.RedPao;//红炮
            arrChessBoard[1, 7] = Chess.RedBing;//红兵            
            arrChessBoard[3, 7] = Chess.RedBing;//红兵          
            arrChessBoard[5, 7] = Chess.RedBing;//红兵           
            arrChessBoard[7, 7] = Chess.RedBing;//红兵         
            arrChessBoard[9, 7] = Chess.RedBing;//红兵

            //绘制棋盘棋子
            ChessBoardDraw(arrChessBoard, mirrorChessMan);
        }

        /// <summary>
        /// 根据棋盘数组绘制棋盘和棋子（注意：数组上下标与棋盘坐标位置是对应关系，上标对应坐标X，下标对应坐标Y）
        /// </summary>
        /// <param name="arrChessBoard">棋盘数组</param>
        /// <param name="mirrorChessMan">标示是否镜像绘制棋子</param>
        public void ChessBoardDraw(Chess[,] arrChessBoard, bool mirrorChessMan)
        {
            //获取嵌入资源
            ResourceManager resource = new ResourceManager(typeof(Resource));

            //清空并绘制空棋盘
            Image imgChessboard = (Image)resource.GetObject("ChessBoard");  //棋盘
            chessGraphics.DrawImage(imgChessboard, 0, 0, imgChessboard.Width, imgChessboard.Height);

            //将所有棋盘数组清空
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    Chess chess = arrChessBoard[i, j];
                    if (chess != Chess.NoneChess)
                    {
                        //绘制棋子
                        chessMan.ChessDraw(i, j, chess, mirrorChessMan);
                    }
                }
            }
        }
    }
}
