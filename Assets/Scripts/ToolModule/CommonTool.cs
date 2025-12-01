using ExcelDataReader;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class CommonTool
{
    private static Dictionary<ColorEnum, Color> colorMap = new Dictionary<ColorEnum, Color>()
    {
        { ColorEnum.none, Color.white },
        { ColorEnum.red, Color.red },
        { ColorEnum.yellow, Color.yellow },
        { ColorEnum.blue, Color.blue },
        { ColorEnum.green, Color.green },
        { ColorEnum.light_blue, new Color(0.5f, 0.8f, 1f) }, // 自定义浅蓝色
        { ColorEnum.orange, new Color(1f, 0.5f, 0f) },
        { ColorEnum.grey, new Color(0.8f, 0.8f, 0.8f) },
        { ColorEnum.purple, new Color(0.5f, 0f, 0.5f) },
        { ColorEnum.black, new Color(0.25f, 0.25f, 0.25f,1) }
    };

    public static Color GetColor(this ColorEnum colorEnum)
    {
        if (colorMap.TryGetValue(colorEnum, out Color color))
        {
            return color;
        }
        return Color.white; // 默认颜色
    }

    public static float GetRotation(this float fill)
    {
        if (fill > .7f) return 70;
        if (fill > .45f) return 90;
        if (fill > .20f) return 100f;
        return 120f;
    }

    public static Stack<T> StableRandomSort<T>(this Stack<T> stack)
    {
        System.Random rand = new System.Random();
        List<T> originalList = stack.ToList();
        List<T> shuffledList;

        do
        {
            // 随机排序
            shuffledList = originalList
                .GroupBy(x => x)
                .OrderBy(g => rand.Next())
                .SelectMany(g => g)
                .ToList();

            // 如果随机后的顺序与原始顺序相同，重新随机
        } while (IsSequenceEqual(originalList, shuffledList));

        shuffledList.Reverse(); // 恢复栈的LIFO特性
        return new Stack<T>(shuffledList);
    }

    //public static List<T> ListRandomSort<T>(this List<T> tempList)
    //{
    //    System.Random rand = new System.Random();
    //    List<T> shuffledList;

    //    do
    //    {
    //        // 随机排序
    //        shuffledList = tempList
    //            .GroupBy(x => x)
    //            .OrderBy(g => rand.Next())
    //            .SelectMany(g => g)
    //            .ToList();

    //        // 如果随机后的顺序与原始顺序相同，重新随机
    //    } while (IsSequenceEqual(tempList, shuffledList));
    //    return shuffledList;
    //}


    public static void ShuffleList<T>(this List<T> list, int? seed = null)
    {
        var rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[j], list[i]) = (list[i], list[j]);
        }
    }

    private static bool IsSequenceEqual<T>(List<T> list1, List<T> list2)
    {
        if (list1.Count != list2.Count)
            return false;

        for (int i = 0; i < list1.Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(list1[i], list2[i]))
                return false;
        }

        return true;
    }

    #region ExcelConvert
    public static string ConvertExcelToJson(string excelFilePath,string savePath = "Assets/Resources/JsonRes")
    {
        // 打开Excel文件
        using (var stream = File.Open(excelFilePath, FileMode.Open, FileAccess.Read))
        {
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet();
                DataTable dataTable = result.Tables[0]; // 读取第一张表

                var columnNames = new List<string>();
                var columnTypes = new List<string>();

                // 读取第一行：参数名
                foreach (DataColumn column in dataTable.Columns)
                {
                    columnNames.Add(dataTable.Rows[0][column.ColumnName].ToString());
                }

                // 读取第三行：参数类型
                foreach (DataColumn column in dataTable.Columns)
                {
                    columnTypes.Add(dataTable.Rows[2][column.ColumnName].ToString());
                }

                // 处理数据，从第三行开始
                var dataList = new List<Dictionary<string, object>>();
                for (int i = 3; i < dataTable.Rows.Count; i++)
                {
                    var rowDict = new Dictionary<string, object>();
                    for (int j = 0; j < dataTable.Columns.Count; j++)
                    {
                        string columnName = columnNames[j];
                        string columnType = columnTypes[j];
                        object cellValue = dataTable.Rows[i][j];

                        // 根据参数类型进行转换
                        if (columnType.Equals("int"))
                        {
                            rowDict[columnName] = Convert.ToInt32(cellValue);
                        }
                        else if (columnType.Equals("float"))
                        {
                            rowDict[columnName] = Convert.ToSingle(cellValue);
                        }
                        else if (columnType.Equals("string"))
                        {
                            rowDict[columnName] = Convert.ToString(cellValue);
                        }
                        else if (columnType.Equals("List<int>"))
                        {
                            // 假设是以逗号分隔的字符串
                            rowDict[columnName] = new List<int>(Array.ConvertAll(cellValue.ToString().Split(','), int.Parse));
                        }
                        else
                        {
                            rowDict[columnName] = cellValue;
                        }
                    }
                    dataList.Add(rowDict);
                }

                var tempJson = JsonConvert.SerializeObject(dataList, Formatting.Indented);

                // 转换为JSON
                return tempJson;
            }
        }
    }
    #endregion
}

