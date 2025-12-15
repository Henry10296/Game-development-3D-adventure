using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
    private static Transform lookAtDir = null;

    /// <summary>
    /// 获取旋转路径（一个点绕另一个点旋转）
    /// </summary>
    /// <param name="pos">旋转点</param>
    /// <param name="pivot">中心点</param>
    /// <param name="axis">旋转轴</param>
    /// <param name="angle">旋转角度</param>
    /// <param name="segment">路径点数量</param>
    public static Vector3[] GetRoundPath(Vector3 pos, Vector3 pivot, Vector3 axis, float angle, int segment = 10)
    {
        List<Vector3> path = new List<Vector3>();
        Vector3 dir = pos - pivot;
        float deltaAngle = angle / segment;
        for (int i = 0; i <= segment; i++)
        {
            Vector3 rotateDir = Quaternion.AngleAxis(deltaAngle * i, axis) * dir;
            path.Add(pivot + rotateDir);
        }
        return path.ToArray();
    }

    /// <summary>
    /// 根据T值，计算贝塞尔曲线上面相对应的点
    /// </summary>
    /// <param name="t">T值</param>
    /// <param name="p0">起始点</param>
    /// <param name="p1">控制点</param>
    /// <param name="p2">目标点</param>
    /// <returns>根据T值计算出来的贝赛尔曲线点</returns>
    private static Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector3 p = uu * p0;
        p += 2 * u * t * p1;
        p += tt * p2;

        return p;
    }

    /// <summary>
    /// 获取存储贝塞尔曲线点的数组
    /// </summary>
    /// <param name="startPoint"></param>起始点
    /// <param name="controlPoint"></param>控制点
    /// <param name="endPoint"></param>目标点
    /// <param name="segmentNum"></param>采样点的数量
    /// <returns></returns>存储贝塞尔曲线点的数组
    public static Vector3[] GetBeizerList(Vector3 startPoint, Vector3 controlPoint, Vector3 endPoint, int segmentNum)
    {
        Vector3[] path = new Vector3[segmentNum];
        for (int i = 1; i <= segmentNum; i++)
        {
            float t = i / (float)segmentNum;
            Vector3 pixel = CalculateCubicBezierPoint(t, startPoint,
                controlPoint, endPoint);
            path[i - 1] = pixel;
        }
        return path;
    }

    /// <summary>
    /// 计算直线与平面的焦点
    /// </summary>
    /// <param name="point">直线上一点</param>
    /// <param name="dir">直线的方向</param>
    /// <param name="planePoint">平面上一点</param>
    /// <param name="planeNormal">平面发现方向</param>
    /// <returns></returns>
    public static Vector3 GetIntersectWithLineAndPlane(Vector3 point, Vector3 dir, Vector3 planePoint, Vector3 planeNormal)
    {
        float d = Vector3.Dot(planePoint - point, planeNormal) / Vector3.Dot(dir.normalized, planeNormal);
        Vector3 center = d * dir.normalized + point;
        return center;
    }

    //获取路径长度
    public static float GetPathDistance(Vector3[] path)
    {
        float dis = 0f;
        for (int i = 1; i < path.Length; i++)
        {
            dis += Vector3.Distance(path[i], path[i - 1]);
        }
        return dis;
    }

    //获取LookAt旋转
    public static Vector3 GetLookAtEuler(Vector3 targetPos, Vector3 lookPos)
    {
        if (lookAtDir == null)
        {
            GameObject go = new GameObject("LookAtDir");
            lookAtDir = go.transform;
        }
        lookAtDir.position = targetPos;
        lookAtDir.LookAt(lookPos);
        return lookAtDir.eulerAngles;
    }


}
