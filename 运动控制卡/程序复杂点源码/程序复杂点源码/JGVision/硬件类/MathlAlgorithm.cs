
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision
{
    /// <summary>
    /// 此类封装所有有关数学方面的算法
    /// </summary>
    public class MathlAlgorithm
    {
        #region 通过3点计算圆心坐标位置
        public PointF CalCirCenPosByThreePoint(PointF point)
        { 
            return new PointF(point.X, point.Y);
        }
        public (double x, double y) CalculateCircleCenter(double x1, double y1,double x2, double y2,double x3, double y3)
        {
            // 检查三点是否共线
            if (Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)) < 1e-10)
            {
                throw new ArgumentException("三点共线，无法形成圆");
            }

            // 计算垂直平分线的交点（圆心）
            double cx, cy;

            if (Math.Abs(y2 - y1) < 1e-10) // P1P2水平
            {
                double m2 = -(x3 - x2) / (double)(y3 - y2);
                double b2 = (y2 + y3) / 2 - m2 * (x2 + x3) / 2;
                cx = (x1 + x2) / 2.0;
                cy = m2 * cx + b2;
            }
            else if (Math.Abs(y3 - y2) < 1e-10) // P2P3水平
            {
                double m1 = -(x2 - x1) / (double)(y2 - y1);
                double b1 = (y1 + y2) / 2 - m1 * (x1 + x2) / 2;
                cx = (x2 + x3) / 2.0;
                cy = m1 * cx + b1;
            }
            else
            {
                // 通用计算公式
                double m1 = -(x2 - x1) / (double)(y2 - y1);
                double m2 = -(x3 - x2) / (double)(y3 - y2);

                double b1 = (y1 + y2) / 2 - m1 * (x1 + x2) / 2;
                double b2 = (y2 + y3) / 2 - m2 * (x2 + x3) / 2;

                cx = (b2 - b1) / (m1 - m2);
                cy = m1 * cx + b1;
            }

            return (cx, cy);
        }

        #endregion

        #region 通过仿射矩形的中心点坐标角度与长度和宽度 计算四个顶点的坐标
        /// <summary>
        /// 计算仿射旋转矩形的四个顶点坐标
        /// </summary>
        /// <param name="center">中心点坐标</param>
        /// <param name="length">矩形长度（水平方向尺寸）</param>
        /// <param name="width">矩形宽度（垂直方向尺寸）</param>
        /// <param name="angleDegrees">旋转角度（度）</param>
        /// <returns>四个顶点坐标（顺序：左上、右上、右下、左下）</returns>
        public List<PointF> CalAffineRecPoint(PointF center, float length, float width, float angleDegrees)
        {
            // 将角度转换为弧度
            float angleRadians = angleDegrees * (float)Math.PI / 180.0f;

            // 计算旋转矩阵的余弦和正弦值
            float cosTheta = (float)Math.Cos(angleRadians);
            float sinTheta = (float)Math.Sin(angleRadians);

            // 计算半长和半宽
            float halfLength = length / 2.0f;
            float halfWidth = width / 2.0f;

            // 定义未旋转时的局部坐标
            PointF[] localPoints = new PointF[]
            {
            new PointF(-halfLength, halfWidth),   // 左上
            new PointF(halfLength, halfWidth),    // 右上
            new PointF(halfLength, -halfWidth),   // 右下
            new PointF(-halfLength, -halfWidth)   // 左下
            };

            // 应用旋转和平移变换
            List<PointF> vertices = new List<PointF>();
            foreach (PointF point in localPoints)
            {
                // 应用旋转矩阵
                float xRotated = point.X * cosTheta - point.Y * sinTheta;
                float yRotated = point.X * sinTheta + point.Y * cosTheta;

                // 平移至中心点
                float xGlobal = center.X + xRotated;
                float yGlobal = center.Y + yRotated;

                vertices.Add(new PointF(xGlobal, yGlobal));
            }

            return vertices;
        }
        #endregion

        #region 由一个点生成一个圆形矩阵
        /// <summary>
        /// 生成圆形点阵
        /// </summary>
        /// <param name="center">中心点坐标</param>
        /// <param name="radius">圆半径</param>
        /// <param name="count">点的数量</param>
        /// <param name="startAngle">起始角度（度）</param>
        /// <param name="clockwise">是否顺时针</param>
        /// <returns>圆形分布的点集合</returns>
        public  List<PointF> GenCircleArray(PointF center, float radius, int count,float startAngle = 0, bool clockwise = true)
        {
            if (count <= 0)
                throw new ArgumentException("点的数量必须大于0", nameof(count));

            List<PointF> points = new List<PointF>(count);

            // 角度转换因子：度转弧度
            const float degToRad = (float)Math.PI / 180f;

            // 计算角度步长
            float angleStep = 360f / count;

            // 方向因子：顺时针为-1，逆时针为1
            int direction = clockwise ? -1 : 1;

            for (int i = 0; i < count; i++)
            {
                // 计算当前角度（弧度）
                float angle = (startAngle + direction * i * angleStep) * degToRad;

                // 计算点的坐标
                float x = center.X + radius * (float)Math.Cos(angle);
                float y = center.Y + radius * (float)Math.Sin(angle);

                points.Add(new PointF(x, y));
            }

            return points;
        }
        #endregion

        #region 由一系列的点与坐标集合生成一个环形的圆形矩阵
        /// <summary>
        /// 生成多环点阵（同心圆）
        /// </summary>
        /// <param name="center">中心点</param>
        /// <param name="radii">半径集合</param>
        /// <param name="counts">每环点数集合</param>
        /// <param name="startAngles">每环起始角度集合</param>
        /// <param name="clockwise">是否顺时针</param>
        /// <returns>多环点阵集合</returns>
        public  List<PointF> GenMultiRingArray(PointF center, float[] radii, int[] counts,float[] startAngles = null, bool clockwise = true)
        {
            if (radii.Length != counts.Length)
                throw new ArgumentException("半径数量与点数数量必须一致");

            if (startAngles != null && startAngles.Length != radii.Length)
                throw new ArgumentException("起始角度数量必须与半径数量一致");

            List<PointF> allPoints = new List<PointF>();

            for (int ring = 0; ring < radii.Length; ring++)
            {
                float startAngle = startAngles?[ring] ?? 0;
                var ringPoints = GenCircleArray(
                    center, radii[ring], counts[ring], startAngle, clockwise);

                allPoints.AddRange(ringPoints);
            }

            return allPoints;
        }
        #endregion

        #region 由一个点生成一个以它为起点的矩形矩阵
        /// <summary>
        /// 生成矩形点阵
        /// </summary>
        /// <param name="startPoint">起始点（左上角）</param>
        /// <param name="columns">列数</param>
        /// <param name="rows">行数</param>
        /// <param name="deltaX">列间距</param>
        /// <param name="deltaY">行间距</param>
        /// <returns>矩形点阵集合</returns>
        public  List<PointF> GenerateMatrix(PointF startPoint, int columns, int rows,float deltaX, float deltaY)
        {
            if (columns <= 0 || rows <= 0)
                throw new ArgumentException("行数和列数必须大于0");

            List<PointF> points = new List<PointF>(columns * rows);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    float x = startPoint.X + col * deltaX;
                    float y = startPoint.Y + row * deltaY;
                    points.Add(new PointF(x, y));
                }
            }

            return points;
        }
        #endregion

        #region 由一个点生成一个以它为中心的矩形矩阵
        /// <summary>
        /// 生成中心对称的矩形点阵
        /// </summary>
        /// <param name="center">中心点</param>
        /// <param name="columns">列数</param>
        /// <param name="rows">行数</param>
        /// <param name="deltaX">列间距</param>
        /// <param name="deltaY">行间距</param>
        /// <returns>中心对称的矩形点阵</returns>
        public  List<PointF> GenerateCenteredMatrix(PointF center, int columns, int rows,float deltaX, float deltaY)
        {
            // 计算起始点（左上角）
            float startX = center.X - (columns - 1) * deltaX / 2;
            float startY = center.Y - (rows - 1) * deltaY / 2;

            return GenerateMatrix(new PointF(startX, startY), columns, rows, deltaX, deltaY);
        }
        #endregion

        #region 由一个点生成带偏移的矩阵
        /// <summary>
        /// 生成带偏移的随机点阵
        /// </summary>
        /// <param name="startPoint">起始点</param>
        /// <param name="columns">列数</param>
        /// <param name="rows">行数</param>
        /// <param name="deltaX">列间距</param>
        /// <param name="deltaY">行间距</param>
        /// <param name="maxOffset">最大随机偏移量</param>
        /// <param name="seed">随机种子</param>
        /// <returns>带随机偏移的点阵</returns>
        public  List<PointF> GenerateRandomizedMatrix(PointF startPoint, int columns, int rows,float deltaX, float deltaY, float maxOffset = 0, int? seed = null)
        {
            Random rand = seed.HasValue ? new Random(seed.Value) : new Random();
            List<PointF> points = new List<PointF>(columns * rows);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    float baseX = startPoint.X + col * deltaX;
                    float baseY = startPoint.Y + row * deltaY;

                    // 添加随机偏移
                    float offsetX = (float)(rand.NextDouble() * 2 - 1) * maxOffset;
                    float offsetY = (float)(rand.NextDouble() * 2 - 1) * maxOffset;

                    points.Add(new PointF(baseX + offsetX, baseY + offsetY));
                }
            }
            return points;
        }
        #endregion

        #region 己知一条直线的中点坐标与长度和角度 计算出这条直线的起点与结束点坐标
        /// <summary>
        /// 己知一条直线的中点坐标与长度和角度 计算出这条直线的起点与结束点坐标
        /// </summary>
        /// <param name="x">中心点x坐标</param>
        /// <param name="y">中心点y坐标</param>
        /// <param name="length">长度</param>
        /// <param name="deg">角度</param>
        /// <param name="is_image_coordsys">是否是图像坐标系</param>
        /// <returns>返回直线的起点与结束点坐标</returns>
        public (PointF start,PointF end)CalStartEndPoint(double x,double y,double length,double deg,bool is_image_coordsys=true)
        {
            double phi = deg * Math.PI / 180d;
            double half_length = length / 2d;
            double dx=half_length*Math.Cos(phi);
            double dy=half_length*Math.Sin(phi);
            if(is_image_coordsys )
            {
                PointF start = new PointF((float)(x - dx), (float)(y + dy));
                PointF end = new PointF((float)(x +dx), (float)(y - dy));
                return (start,end);
            }
            else
            {
                PointF start = new PointF((float)(x - dx), (float)(y - dy));
                PointF end = new PointF((float)(x + dx), (float)(y + dy));
                return (start,end);
            }
        }

        #endregion

        #region 判断一个轮廓上的某一部分点或所有的点是否在一个不带旋转的标准的矩形轮廓内
        /// <summary>
        /// 判断轮廓上是否有任意点在矩形内
        /// </summary>
        public  bool AnyPointInRectangle(List<PointF> contourPoints,List<PointF> rectPoints)
        {
            GetRectangleBounds(rectPoints, out float minX, out float maxX, out float minY, out float maxY);

            foreach (var point in contourPoints)
            {
                if (IsPointInAxisAlignedRectangle(point, minX, maxX, minY, maxY))
                    return true;
            }

            return false;
        }
        /// <summary>
        /// 判断轮廓上所有点是否都在矩形内
        /// </summary>
        public bool AllPointsInRectangle(List<PointF> contourPoints,List<PointF> rectPoints)
        {
            GetRectangleBounds(rectPoints, out float minX, out float maxX, out float minY, out float maxY);

            foreach (var point in contourPoints)
            {
                if (!IsPointInAxisAlignedRectangle(point, minX, maxX, minY, maxY))
                    return false;
            }

            return true;
        }
        /// <summary>
        /// 计算非旋转矩形的最小边界
        /// </summary>
        void GetRectangleBounds(List<PointF> rectPoints,out float minX, out float maxX, out float minY, out float maxY)
        {
            if (rectPoints == null || rectPoints.Count < 2)
                throw new ArgumentException("矩形轮廓至少需要2个点");

            minX = float.MaxValue;
            maxX = float.MinValue;
            minY = float.MaxValue;
            maxY = float.MinValue;

            foreach (var point in rectPoints)
            {
                if (point.X < minX) minX = point.X;
                if (point.X > maxX) maxX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.Y > maxY) maxY = point.Y;
            }
        }
        /// <summary>
        /// 判断单个点是否在非旋转矩形内
        /// </summary>
        bool IsPointInAxisAlignedRectangle(PointF point,float minX, float maxX, float minY, float maxY)
        {
            return point.X >= minX && point.X <= maxX &&point.Y >= minY && point.Y <= maxY;
        }


        #endregion

        #region 最小二乘法拟合平面
        public (float[] x, float[] z) LeastSquareTend(float[] xx, float[] zz)
        {

            double[] newx = Array.ConvertAll(xx, t => (double)t);
            double[] newz = Array.ConvertAll(zz, t => (double)t);
            int n = zz.Length;
            double sumX = 0;
            double sumY = 0;
            double sumXY = 0;
            double sumX2 = 0;
            // 计算各项求和值
            for (int i = 0; i < n; i++)
            {
                sumX += newx[i];
                sumY += newz[i];
                sumXY += newx[i] * newz[i];
                sumX2 += newx[i] * newx[i];
            }
            // 根据最小二乘法公式计算斜率和截距
            double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);//斜率
            double intercept = (sumY - slope * sumX) / n;//截距
            List<float> lminx = new List<float>();
            List<float> lminz = new List<float>();
            List<float> n1 = new List<float>();
            for (int i = 0; i < zz.Length; i++)
            {

                lminz.Add((float)(zz[i] - (slope * xx[i] + intercept)));
                n1.Add((float)(slope * xx[i] + intercept));
            }
            double r2 = CalculateR2(newz, n1.ToArray());
            return (xx, lminz.ToArray());
        }
        double CalculateR2(double[] yActual, float[] yPredicted)
        {
            //r2(决定系数)=ssr/sst;
            //当r2==1时，表示拟合直线完全通过所有数据点，是最佳拟合情况；越接近 1，说明拟合直线对数据的解释能力越强，拟合效果越好。一般来说，在到0-1之间
            double yMean = 0;
            for (int i = 0; i < yActual.Length; i++)
            {
                yMean += yActual[i];
            }
            yMean /= yActual.Length;

            double sst = 0;
            double ssr = 0;
            for (int i = 0; i < yActual.Length; i++)
            {
                sst += Math.Pow(yActual[i] - yMean, 2);
                ssr += Math.Pow(yPredicted[i] - yMean, 2);
            }

            return ssr / sst;
        }
        #endregion

        #region min_max将整个数据集归一化 对于数据分布均匀 边界明确
        public double[]MinMaxNormalize(params double[]z)
        {
            if(z==null|| z.Length == 0) { return Array.Empty<double>(); }
            double min = z.Min();
            double max = z.Max();
            //避免除零错误
            if(Math.Abs(max-min)<double.Epsilon)
            { return z.Select(_=>0.5).ToArray(); }
            return z.Select(x=>(x-min/(max-min))).ToArray();
        }
        #endregion

        #region z_score将整个数据集归一化 符合正态分布 且存在异常值
        public double[]ZScroeNormalize(params double[]z)
        {
            if(z== null|| z.Length == 0)
                return Array.Empty<double>();
            double mean = z.Average();
            double sumofsquares=z.Sum(x=>Math.Pow(x-mean, 2));
            double stddev = Math.Sqrt(sumofsquares / z.Length);
            if (Math.Abs(stddev) < double.Epsilon)
            { return z.Select(_ => 0.0).ToArray(); }
            return z.Select(x=>(x-mean)/stddev).ToArray();
        }
        #endregion

        #region 单个值进行min_max归一化
        public double MinMaxNormalize(double z,double min,double max)
        {
            if (Math.Abs(max - min) < double.Epsilon)
                return 0.5;
            return (z-min)/(max-min);
        }
        #endregion


    }


}


