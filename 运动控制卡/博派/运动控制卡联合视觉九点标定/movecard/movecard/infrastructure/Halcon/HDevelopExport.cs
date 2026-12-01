using HalconDotNet;

namespace VisionNamespace
{
    public partial class HDevelopExport
    {
        public (HTuple x, HTuple y) action(HTuple filepath)
        {
            // Local iconic variables 
            HObject ho_Image, ho_ImageEmphasize, ho_Regions;
            HObject ho_ConnectedRegions, ho_SelectedRegions, ho_SelectedRegions1;
            HObject ho_Skeleton, ho_Contours, ho_SmoothedContours, ho_SelectedXLD;
            HObject ho_UnionContours, ho_ClosedContours;
            HObject ho_OneContour;

            // Local control variables 
            HTuple hv_NumContours = new HTuple(), hv_k = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Col = new HTuple();
            HTuple hv_Count = new HTuple(), hv_MinCol = new HTuple();
            HTuple hv_MinRow = new HTuple(), hv_StartIndex = new HTuple();
            HTuple hv_i = new HTuple();
            HTuple hv_S = new HTuple(), hv_R = new HTuple(), hv_C = new HTuple();
            HTuple hv_R2 = new HTuple(), hv_C2 = new HTuple();
            HTuple hv_RotRow = new HTuple(), hv_RotCol = new HTuple();
            HTuple hv_AllRow = new HTuple(), hv_AllCol = new HTuple();
            HTuple hv_c_i = new HTuple(), hv_r_i = new HTuple();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ImageEmphasize);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
            HOperatorSet.GenEmptyObj(out ho_Skeleton);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_SmoothedContours);
            HOperatorSet.GenEmptyObj(out ho_SelectedXLD);
            HOperatorSet.GenEmptyObj(out ho_UnionContours);
            HOperatorSet.GenEmptyObj(out ho_ClosedContours);
            HOperatorSet.GenEmptyObj(out ho_OneContour);

            ho_Image.Dispose();
            HOperatorSet.ReadImage(out ho_Image, filepath);

            ho_ImageEmphasize.Dispose();
            HOperatorSet.Emphasize(ho_Image, out ho_ImageEmphasize, 7, 7, 1);
            ho_Regions.Dispose();
            HOperatorSet.Threshold(ho_ImageEmphasize, out ho_Regions, 0, 52);
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_Regions, out ho_ConnectedRegions);
            ho_SelectedRegions.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                "and", 559.7, 7898.01);
            ho_SelectedRegions1.Dispose();
            HOperatorSet.SelectShape(ho_SelectedRegions, out ho_SelectedRegions1, (new HTuple("area")).TupleConcat(
                "row"), "and", (new HTuple(559.7)).TupleConcat(161.66), (new HTuple(7898.01)).TupleConcat(
                265.02));

            //提取骨线
            ho_Skeleton.Dispose();
            HOperatorSet.Skeleton(ho_SelectedRegions1, out ho_Skeleton);
            //将骨架区域转为轮廓（使用 generalize1 模式避免长线断裂）
            ho_Contours.Dispose();
            HOperatorSet.GenContoursSkeletonXld(ho_Skeleton, out ho_Contours, 1, "filter");
            //骨线平滑处理
            ho_SmoothedContours.Dispose();
            HOperatorSet.SmoothContoursXld(ho_Contours, out ho_SmoothedContours, 5);
            ho_SelectedXLD.Dispose();
            HOperatorSet.SelectShapeXld(ho_SmoothedContours, out ho_SelectedXLD, "contlength",
                "and", 7.21, 500);
            //连接端点相邻的轮廓，MaxDistAbs=10 是绝对距离阈值
            ho_UnionContours.Dispose();
            HOperatorSet.UnionAdjacentContoursXld(ho_SelectedXLD, out ho_UnionContours, 20,
                1, "attr_keep");
            //将轮廓首尾相连，形成闭合轮廓
            ho_ClosedContours.Dispose();
            HOperatorSet.CloseContoursXld(ho_UnionContours, out ho_ClosedContours);

            //============================================================
            // 逐轮廓处理：统一顺时针 + 旋转到左上角起点
            //============================================================
            hv_NumContours.Dispose();
            HOperatorSet.CountObj(ho_ClosedContours, out hv_NumContours);

            hv_AllRow.Dispose(); hv_AllRow = new HTuple();
            hv_AllCol.Dispose(); hv_AllCol = new HTuple();

            for (hv_k = 1; hv_k.TupleLessEqual(hv_NumContours); hv_k = hv_k.TupleAdd(1))
            {
                ho_OneContour.Dispose();
                HOperatorSet.SelectObj(ho_ClosedContours, out ho_OneContour, hv_k);

                hv_Row.Dispose(); hv_Col.Dispose();
                HOperatorSet.GetContourXld(ho_OneContour, out hv_Row, out hv_Col);

                hv_Count.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Count = new HTuple(hv_Row.TupleLength());
                }

                if ((int)(new HTuple(hv_Count.TupleGreaterEqual(3))) != 0)
                {
                    // ----------------------------------------------------
                    // 步骤 1：有向面积，统一为顺时针（图像坐标 Y 向下）
                    //         S > 0 ==> 视觉顺时针；S < 0 ==> 逆时针
                    // ----------------------------------------------------
                    hv_S.Dispose(); hv_S = 0.0;
                    HTuple end_valS = hv_Count - 2;
                    for (hv_i = 0; hv_i.Continue(end_valS, 1); hv_i = hv_i.TupleAdd(1))
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_S = hv_S + (hv_Col.TupleSelect(hv_i) * hv_Row.TupleSelect(hv_i + 1)
                                - hv_Col.TupleSelect(hv_i + 1) * hv_Row.TupleSelect(hv_i));
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_S = hv_S + (hv_Col.TupleSelect(hv_Count - 1) * hv_Row.TupleSelect(0)
                            - hv_Col.TupleSelect(0) * hv_Row.TupleSelect(hv_Count - 1));
                    }

                    hv_R.Dispose(); hv_R = new HTuple(hv_Row);
                    hv_C.Dispose(); hv_C = new HTuple(hv_Col);

                    if ((int)(new HTuple(hv_S.TupleLess(0))) != 0)
                    {
                        // 逆时针 -> 反转成顺时针
                        hv_R2.Dispose(); hv_R2 = new HTuple();
                        hv_C2.Dispose(); hv_C2 = new HTuple();
                        HTuple end_valRev = 0;
                        HTuple step_valRev = -1;
                        HTuple start_valRev = hv_Count - 1;
                        for (hv_i = start_valRev; hv_i.Continue(end_valRev, step_valRev); hv_i = hv_i.TupleAdd(step_valRev))
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_R2 = hv_R2.TupleConcat(hv_Row.TupleSelect(hv_i));
                                hv_C2 = hv_C2.TupleConcat(hv_Col.TupleSelect(hv_i));
                            }
                        }
                        hv_R.Dispose(); hv_R = new HTuple(hv_R2);
                        hv_C.Dispose(); hv_C = new HTuple(hv_C2);
                    }

                    // ----------------------------------------------------
                    // 步骤 2：找“左上角”起点（Col 最小 -> Row 最小）
                    // ----------------------------------------------------
                    hv_MinCol.Dispose(); hv_MinCol = 9999999.0;
                    hv_MinRow.Dispose(); hv_MinRow = 9999999.0;
                    hv_StartIndex.Dispose(); hv_StartIndex = 0;

                    HTuple end_val2 = hv_Count - 1;
                    for (hv_i = 0; hv_i.Continue(end_val2, 1); hv_i = hv_i.TupleAdd(1))
                    {
                        hv_c_i.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_c_i = hv_C.TupleSelect(hv_i);
                        }
                        hv_r_i.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_r_i = hv_R.TupleSelect(hv_i);
                        }

                        bool isLess = (int)(new HTuple(hv_c_i.TupleLess(hv_MinCol))) != 0;
                        bool isEqualAndHigher = ((int)(new HTuple(hv_c_i.TupleEqual(hv_MinCol))) != 0)
                            && ((int)(new HTuple(hv_r_i.TupleLess(hv_MinRow))) != 0);

                        if (isLess || isEqualAndHigher)
                        {
                            hv_MinCol.Dispose(); hv_MinCol = new HTuple(hv_c_i);
                            hv_MinRow.Dispose(); hv_MinRow = new HTuple(hv_r_i);
                            hv_StartIndex.Dispose(); hv_StartIndex = new HTuple(hv_i);
                        }
                    }

                    // ----------------------------------------------------
                    // 步骤 3：循环旋转，让 StartIndex 成为首元素
                    // ----------------------------------------------------
                    hv_RotRow.Dispose(); hv_RotRow = new HTuple();
                    hv_RotCol.Dispose(); hv_RotCol = new HTuple();

                    if ((int)(new HTuple(hv_StartIndex.TupleGreater(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_RotRow = hv_RotRow.TupleConcat(hv_R.TupleSelectRange(hv_StartIndex, hv_Count - 1));
                            hv_RotRow = hv_RotRow.TupleConcat(hv_R.TupleSelectRange(0, hv_StartIndex - 1));
                            hv_RotCol = hv_RotCol.TupleConcat(hv_C.TupleSelectRange(hv_StartIndex, hv_Count - 1));
                            hv_RotCol = hv_RotCol.TupleConcat(hv_C.TupleSelectRange(0, hv_StartIndex - 1));
                        }
                    }
                    else
                    {
                        hv_RotRow.Dispose(); hv_RotRow = new HTuple(hv_R);
                        hv_RotCol.Dispose(); hv_RotCol = new HTuple(hv_C);
                    }

                    // ----------------------------------------------------
                    // 步骤 4：拼接到总结果
                    // ----------------------------------------------------
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_AllRow = hv_AllRow.TupleConcat(hv_RotRow);
                        hv_AllCol = hv_AllCol.TupleConcat(hv_RotCol);
                    }
                }
            }

            // 释放资源
            ho_Image.Dispose();
            ho_ImageEmphasize.Dispose();
            ho_Regions.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_SelectedRegions1.Dispose();
            ho_Skeleton.Dispose();
            ho_Contours.Dispose();
            ho_SmoothedContours.Dispose();
            ho_SelectedXLD.Dispose();
            ho_UnionContours.Dispose();
            ho_ClosedContours.Dispose();
            ho_OneContour.Dispose();

            hv_Row.Dispose();
            hv_Col.Dispose();
            hv_Count.Dispose();
            hv_MinCol.Dispose();
            hv_MinRow.Dispose();
            hv_StartIndex.Dispose();
            hv_i.Dispose();
            hv_S.Dispose();
            hv_R.Dispose();
            hv_C.Dispose();
            hv_R2.Dispose();
            hv_C2.Dispose();
            hv_RotRow.Dispose();
            hv_RotCol.Dispose();
            hv_NumContours.Dispose();
            hv_k.Dispose();
            hv_c_i.Dispose();
            hv_r_i.Dispose();

            // 返回 (Col, Row) 即 (x, y)
            HTuple resultX = hv_AllRow;
            HTuple resultY = hv_AllCol;
            hv_AllRow.Dispose();
            hv_AllCol.Dispose();

            return (resultX, resultY);
        }
    }
}