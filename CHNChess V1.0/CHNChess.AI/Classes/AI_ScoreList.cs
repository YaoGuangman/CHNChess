using System;
using System.Collections.Generic;
using System.Text;

namespace CHNChess.AI
{
    /// <summary>
    /// 分数记录表
    /// </summary>
    public class AI_ScoreList
    {
        /// <summary>
        /// 移动信息分数记录表
        /// </summary>
        public int[,] scoreList = new int[132, 132];  //历史分数记录表

        /// <summary>
        /// 重置分数记录表分数
        /// </summary>
        public void ResetHistoryScore()
        {
            scoreList = new int[132, 132];  //重分配历史分数记录表
        }

        /// <summary>
        /// 获取分数记录表分数
        /// </summary>
        /// <param name="move">移动信息</param>
        /// <returns></returns>
        public int GetHistoryScore(Move move)
        {
            int nStartPoint, nEndPoint;

            // 将位置坐标转换为数组下标
            nStartPoint = move.StartPoint.X * 9 + move.StartPoint.Y;
            nEndPoint = move.EndPoint.X * 9 + move.EndPoint.Y;

            return scoreList[nStartPoint, nEndPoint];  //返回分数记录表中的分数
        }

        /// <summary>
        /// 设置分数记录表分数
        /// </summary>
        /// <param name="move">移动信息</param>
        /// <param name="nDepth">当前深度</param>
        public void SetHistoryScore(Move move, int nDepth)
        {
            int nStartPoint, nEndPoint;

            // 将位置坐标转换为数组下标
            nStartPoint = move.StartPoint.X * 9 + move.StartPoint.Y;
            nEndPoint = move.EndPoint.X * 9 + move.EndPoint.Y;

            scoreList[nStartPoint, nEndPoint] += (int)Math.Pow(2, nDepth); //设置分数记录表分数增量为2的nDepth次方
        }

        /// <summary>
        /// 按照分数记录表分数对移动列表进行降序排序
        /// </summary>
        /// <param name="moveList">移动信息列表</param>
        /// <returns>返回：排序后的移动信息列表</returns>
        public List<Move> MoveListDescSort(List<Move> moveList)
        {
            //排序后的移动列表
            List<Move> moveListDesc = moveList;

            //按照分数记录表分值冒泡排序移动信息列表
            Move moveTemp = new Move();
            for (int i = 0; i < moveList.Count; i++)
            {
                for (int j = i + 1; j < moveList.Count; j++)
                {
                    int iScore = GetHistoryScore(moveList[i]);//获取分数记录表分数
                    int jScore = GetHistoryScore(moveList[j]);//获取分数记录表分数

                    if (jScore > iScore)
                    {
                        moveTemp = moveList[j];
                        moveList[j] = moveList[i];
                        moveList[i] = moveTemp;
                    }
                }
            }

            return moveListDesc;//返回排序后的移动信息列表
        }
    }
}
