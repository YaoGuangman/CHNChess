using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//
using System.Resources;//

namespace CHNChess.AI
{
    /// <summary>
    /// 棋子类型枚举（NoneChess：空白位置）
    /// </summary>
    public enum Chess
    {
        NoneChess = 0,
        RedShuai = 1, RedShi = 2, RedXiang = 3, RedMa = 4, RedJv = 5, RedPao = 6, RedBing = 7,
        BlackJiang = 8, BlackShi = 9, BlackXiang = 10, BlackMa = 11, BlackJv = 12, BlackPao = 13, BlackZu = 14
    }

    /// <summary>
    /// 棋子阵营枚举
    /// </summary>
    public enum Team
    {
        Black = 0,
        Red = 1   
    }

    /// <summary>
    /// 棋子类
    /// </summary>
    public class ChessMan
    {
        //创建画图板
        private Graphics chessGraphics;

        /// <summary>
        /// 构造函数初始化新的绘图板
        /// </summary>
        /// <param name="graphics">GDI+</param>
        public ChessMan(Graphics graphics)
        {
            //获取绘图板
            chessGraphics = graphics;
        }

        /// <summary>
        /// 获取某个棋子所在阵营
        /// </summary>
        /// <param name="chess">需要判断阵营的棋子</param>
        public static Team TeamOfChess(Chess chess)
        {
            Team team = Team.Red;
            switch (chess)
            {
                case (Chess.RedShuai):
                case (Chess.RedShi):
                case (Chess.RedXiang):
                case (Chess.RedJv):
                case (Chess.RedMa):
                case (Chess.RedPao):
                case (Chess.RedBing):
                    team = Team.Red;
                    break;
                case (Chess.BlackJiang):
                case (Chess.BlackShi):
                case (Chess.BlackXiang):
                case (Chess.BlackJv):
                case (Chess.BlackMa):
                case (Chess.BlackPao):
                case (Chess.BlackZu):
                    team = Team.Black;
                    break;
            }
            return team;
        }

        /// <summary>
        /// 在指定坐标绘制棋子图像
        /// </summary>
        /// <param name="x">坐标X</param>
        /// <param name="y">坐标Y</param>
        /// <param name="chess">绘制的棋子类型</param>
        /// <param name="mirrorChessMan">标示是否镜像绘制棋子</param>
        public void ChessDraw(int x, int y, Chess chess,bool mirrorChessMan)
        {
            //获取嵌入资源
            ResourceManager resource = new ResourceManager(typeof(Resource));

            if (!mirrorChessMan)
            {
                //根据棋子类型绘制棋子图像
                switch (chess)
                {
                    case (Chess.RedShuai):
                        Image imgRedShuai = (Image)resource.GetObject("R_shuai");//红帅
                        chessGraphics.DrawImage(imgRedShuai, x * 50, y * 50, imgRedShuai.Width, imgRedShuai.Height);
                        break;
                    case (Chess.RedShi):
                        Image imgRedShi = (Image)resource.GetObject("R_shi");//红仕
                        chessGraphics.DrawImage(imgRedShi, x * 50, y * 50, imgRedShi.Width, imgRedShi.Height);
                        break;
                    case (Chess.RedXiang):
                        Image imgRedXiang = (Image)resource.GetObject("R_xiang");//红相
                        chessGraphics.DrawImage(imgRedXiang, x * 50, y * 50, imgRedXiang.Width, imgRedXiang.Height);
                        break;
                    case (Chess.RedJv):
                        Image imgRedJv = (Image)resource.GetObject("R_jv");//红车
                        chessGraphics.DrawImage(imgRedJv, x * 50, y * 50, imgRedJv.Width, imgRedJv.Height);
                        break;
                    case (Chess.RedMa):
                        Image imgRedMa = (Image)resource.GetObject("R_ma");//红馬
                        chessGraphics.DrawImage(imgRedMa, x * 50, y * 50, imgRedMa.Width, imgRedMa.Height);
                        break;
                    case (Chess.RedPao):
                        Image imgRedPao = (Image)resource.GetObject("R_pao");//红炮
                        chessGraphics.DrawImage(imgRedPao, x * 50, y * 50, imgRedPao.Width, imgRedPao.Height);
                        break;
                    case (Chess.RedBing):
                        Image imgRedBing = (Image)resource.GetObject("R_bing");//红兵
                        chessGraphics.DrawImage(imgRedBing, x * 50, y * 50, imgRedBing.Width, imgRedBing.Height);
                        break;
                    case (Chess.BlackJiang):
                        Image imgBlackJiang = (Image)resource.GetObject("B_jiang");//黑将
                        chessGraphics.DrawImage(imgBlackJiang, x * 50, y * 50, imgBlackJiang.Width, imgBlackJiang.Height);
                        break;
                    case (Chess.BlackShi):
                        Image imgBlackShi = (Image)resource.GetObject("B_shi");//黑士
                        chessGraphics.DrawImage(imgBlackShi, x * 50, y * 50, imgBlackShi.Width, imgBlackShi.Height);
                        break;
                    case (Chess.BlackXiang):
                        Image imgBlackXiang = (Image)resource.GetObject("B_xiang");//黑象
                        chessGraphics.DrawImage(imgBlackXiang, x * 50, y * 50, imgBlackXiang.Width, imgBlackXiang.Height);
                        break;
                    case (Chess.BlackJv):
                        Image imgBlackJv = (Image)resource.GetObject("B_jv"); //黑车
                        chessGraphics.DrawImage(imgBlackJv, x * 50, y * 50, imgBlackJv.Width, imgBlackJv.Height);
                        break;
                    case (Chess.BlackMa):
                        Image imgBlackMa = (Image)resource.GetObject("B_ma"); //黑馬
                        chessGraphics.DrawImage(imgBlackMa, x * 50, y * 50, imgBlackMa.Width, imgBlackMa.Height);
                        break;
                    case (Chess.BlackPao):
                        Image imgBlackPao = (Image)resource.GetObject("B_pao");//黑炮
                        chessGraphics.DrawImage(imgBlackPao, x * 50, y * 50, imgBlackPao.Width, imgBlackPao.Height);
                        break;
                    case (Chess.BlackZu):
                        Image imgBlackZu = (Image)resource.GetObject("B_zu");//黑卒
                        chessGraphics.DrawImage(imgBlackZu, x * 50, y * 50, imgBlackZu.Width, imgBlackZu.Height);
                        break;
                }
            }
            //镜像绘制建棋子图像
            else
            {
                //根据棋子类型绘制相反的棋子图像
                switch (chess)
                {
                    case (Chess.RedShuai):
                        Image imgRedShuai = (Image)resource.GetObject("B_jiang");//红帅=黑将图像
                        chessGraphics.DrawImage(imgRedShuai, x * 50, y * 50, imgRedShuai.Width, imgRedShuai.Height);
                        break;
                    case (Chess.RedShi):
                        Image imgRedShi = (Image)resource.GetObject("B_shi");//红仕=黑士图像
                        chessGraphics.DrawImage(imgRedShi, x * 50, y * 50, imgRedShi.Width, imgRedShi.Height);
                        break;
                    case (Chess.RedXiang):
                        Image imgRedXiang = (Image)resource.GetObject("B_xiang");//红相=黑象图像
                        chessGraphics.DrawImage(imgRedXiang, x * 50, y * 50, imgRedXiang.Width, imgRedXiang.Height);
                        break;
                    case (Chess.RedJv):
                        Image imgRedJv = (Image)resource.GetObject("B_jv");//红车=黑车图像
                        chessGraphics.DrawImage(imgRedJv, x * 50, y * 50, imgRedJv.Width, imgRedJv.Height);
                        break;
                    case (Chess.RedMa):
                        Image imgRedMa = (Image)resource.GetObject("B_ma");//红馬=黑马图像
                        chessGraphics.DrawImage(imgRedMa, x * 50, y * 50, imgRedMa.Width, imgRedMa.Height);
                        break;
                    case (Chess.RedPao):
                        Image imgRedPao = (Image)resource.GetObject("B_pao");//红炮=黑炮图像
                        chessGraphics.DrawImage(imgRedPao, x * 50, y * 50, imgRedPao.Width, imgRedPao.Height);
                        break;
                    case (Chess.RedBing):
                        Image imgRedBing = (Image)resource.GetObject("B_zu");//红兵=黑卒图像
                        chessGraphics.DrawImage(imgRedBing, x * 50, y * 50, imgRedBing.Width, imgRedBing.Height);
                        break;
                    case (Chess.BlackJiang):
                        Image imgBlackJiang = (Image)resource.GetObject("R_shuai");//黑将=红帅图像
                        chessGraphics.DrawImage(imgBlackJiang, x * 50, y * 50, imgBlackJiang.Width, imgBlackJiang.Height);
                        break;
                    case (Chess.BlackShi):
                        Image imgBlackShi = (Image)resource.GetObject("R_shi");//黑士=红仕图像
                        chessGraphics.DrawImage(imgBlackShi, x * 50, y * 50, imgBlackShi.Width, imgBlackShi.Height);
                        break;
                    case (Chess.BlackXiang):
                        Image imgBlackXiang = (Image)resource.GetObject("R_xiang");//黑象=红相图像
                        chessGraphics.DrawImage(imgBlackXiang, x * 50, y * 50, imgBlackXiang.Width, imgBlackXiang.Height);
                        break;
                    case (Chess.BlackJv):
                        Image imgBlackJv = (Image)resource.GetObject("R_jv"); //黑车=红车图像
                        chessGraphics.DrawImage(imgBlackJv, x * 50, y * 50, imgBlackJv.Width, imgBlackJv.Height);
                        break;
                    case (Chess.BlackMa):
                        Image imgBlackMa = (Image)resource.GetObject("R_ma"); //黑馬=红马图像
                        chessGraphics.DrawImage(imgBlackMa, x * 50, y * 50, imgBlackMa.Width, imgBlackMa.Height);
                        break;
                    case (Chess.BlackPao):
                        Image imgBlackPao = (Image)resource.GetObject("R_pao");//黑炮=红炮图像
                        chessGraphics.DrawImage(imgBlackPao, x * 50, y * 50, imgBlackPao.Width, imgBlackPao.Height);
                        break;
                    case (Chess.BlackZu):
                        Image imgBlackZu = (Image)resource.GetObject("R_bing");//黑卒=红兵图像
                        chessGraphics.DrawImage(imgBlackZu, x * 50, y * 50, imgBlackZu.Width, imgBlackZu.Height);
                        break;
                }
            }
        }
    }
}
