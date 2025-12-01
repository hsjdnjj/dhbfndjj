using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Text;
using Unity.VisualScripting;
using ExcelDataReader;

public class ExcelToJsonEditor : EditorWindow
{
    private string folderPath = "Assets/_Res/Excle";
    private const string csFolderPath = "Assets/Scripts/DataModule";
    private const string jsonFilePath = "Assets/Resources/JsonRes";
    private List<string> excelFiles = new List<string>();
    private List<Object> addNewExcelSpaceList = new List<Object>();
    private Object addNewExcelSpace;
    private Object OutputPath_json;
    private Object OutputPath_CS;
    private int addExcelNum =0;

    [MenuItem("Tools/Excel To JSON Converter")]
    public static void ShowWindow()
    {
        GetWindow<ExcelToJsonEditor>("Excel To JSON Converter");
    }

    private void OnGUI()
    {
        GUILayout.Label("OutPut Path", EditorStyles.boldLabel);
        OutputPath_json = (Object)EditorGUILayout.ObjectField("Output path of json file", OutputPath_json, typeof(Object), true);
        OutputPath_CS = (Object)EditorGUILayout.ObjectField("Output path of CS file", OutputPath_CS, typeof(Object), true);

        EditorGUILayout.Space(10);
        GUILayout.Label("Excel to JSON Converter", EditorStyles.boldLabel);

        // 文件夹路径输入
        GUILayout.BeginHorizontal();
        folderPath = EditorGUILayout.TextField("Folder Path", folderPath);
        if (GUILayout.Button("Load Excel Files"))
        {
            LoadExcelFiles();
        }
        GUILayout.EndHorizontal();
        for (int i = 0; i < excelFiles.Count; i++)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(excelFiles[i]);
            if (GUILayout.Button("ConverJson", GUILayout.Width(100)))
            {
                SaveJson(excelFiles[i], CommonTool.ConvertExcelToJson(excelFiles[i]));
            }
            if (GUILayout.Button("ConverCSharp", GUILayout.Width(100)))
            {
                GenerateCSharpClassFromExcel(excelFiles[i]);
            }

            if (GUILayout.Button("Remove",GUILayout.Width(70)))
            {
                RemoveFile(excelFiles[i]);
            }
            GUILayout.EndHorizontal();
        }
        // 显示已加载的Excel文件
        EditorGUILayout.Space(10);
        GUILayout.BeginHorizontal(); // 开始水平布局
        GUILayout.FlexibleSpace(); // 添加灵活空间，使内容居中
        GUILayout.Label("ADD NEW EXCEL SPACE", EditorStyles.boldLabel);
        GUILayout.FlexibleSpace(); // 添加灵活空间，使内容居中
        GUILayout.EndHorizontal(); // 结束水平布局
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("AddNewSpace"))
        {
            addExcelNum++;
        }
        if (GUILayout.Button("Remove"))
        {

            if (addExcelNum>0)
            {
                addExcelNum--;
            }
            else
            {
                addExcelNum=0;
            }
        }
        GUILayout.EndHorizontal();
        DealSingleExcel();
        // 转换按钮
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Convert Json"))
        {
            ConvertToJSON();
        }
        if (GUILayout.Button("Convert CSharp"))
        {
            ConvertToCShard();
        }
        GUILayout.EndHorizontal();

    }

    private void LoadExcelFiles()
    {
        excelFiles.Clear();
        string[] files = Directory.GetFiles(folderPath, "*.xlsx", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            excelFiles.Add(file);
        }
    }

    private void SaveJson(string tempPath ,string _json)
    {
        var fileName = tempPath.GetFileNameWithoutExtension();
        var folderPath = GetJsonFolderPath();
        var pathTemp = $"{folderPath}/{fileName}{SuffixEnum.json.GetSuffixStr()}";
        if (File.Exists(pathTemp))
        {
            File.Delete(pathTemp);  // 删除文件
        }
        File.WriteAllText(pathTemp, _json);
    }

    private void RemoveFile(string filePath)
    {
        if (excelFiles.Contains(filePath))
        {
            excelFiles.Remove(filePath);
        }
    }

    private string GetJsonFolderPath()
    {
        var tempJson = GetPath(OutputPath_json);
        if (tempJson.IsUnityNull())
        {
            return jsonFilePath;
        }
        else
        {
            return tempJson;
        }
    }
    private string GetCsFolderPath() {
        var tempCs = GetPath(OutputPath_CS);
        if (tempCs.IsUnityNull())
        {
            return csFolderPath;
        }
        else
        {
            return tempCs;
        }
    }

    private string GetPath(Object ob)
    {
        if (ob.IsUnityNull())
        {
            Debug.LogError($"{ob.name} is null");
            return null;
        }
        return AssetDatabase.GetAssetPath(ob);
    }

    private void ConvertToJSON()
    {
        foreach (var item in addNewExcelSpaceList)
        {
            var tempPath = item.GetObjectPath();
            if (item != null && !excelFiles.Contains(tempPath))
            {
                excelFiles.Add(tempPath);
            }
        }
        foreach (var filePath in excelFiles)
        {

            SaveJson(filePath, CommonTool.ConvertExcelToJson(filePath));
        }
    }

    private void ConvertToCShard()
    {
        foreach (var item in addNewExcelSpaceList)
        {
            var tempPath = item.GetObjectPath();
            if (item != null && !excelFiles.Contains(tempPath))
            {
                excelFiles.Add(tempPath);
            }
        }
        foreach (var filePath in excelFiles)
        {
            Debug.Log(filePath);
            GenerateCSharpClassFromExcel(filePath);
        }
    }

    private string ExcelToJson(string filePath)
    {
        using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
        {
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }
                });

                StringBuilder sb = new StringBuilder();
                foreach (DataTable table in result.Tables)
                {
                    sb.AppendLine($"[");
                    int tempAdd = 0;
                    foreach (DataRow row in table.Rows)
                    {
                        if (tempAdd<2)
                        {
                            tempAdd++;
                            continue;
                        }
                        sb.AppendLine("    {");
                        for (int i = 1; i < table.Columns.Count; i++)
                        {
                            string columnName = table.Columns[i].ColumnName;
                            string cellValue = row[i].ToString();
                            sb.AppendLine($"      \"{columnName}\": \"{cellValue}\"{(i < table.Columns.Count - 1 ? "," : "")}");
                        }
                        sb.AppendLine("    }" + (row != table.Rows[table.Rows.Count - 1] ? "," : ""));
                    }
                    sb.AppendLine("  ]" + (table != result.Tables[result.Tables.Count - 1] ? "," : ""));
                }
                return sb.ToString();
            }
        }
    }

    private void DealSingleExcel()
    {
        addNewExcelSpaceList.Clear();
        for (int i = 0; i < addExcelNum; i++)
        {
            GUILayout.BeginHorizontal();
            addNewExcelSpace = (Object)EditorGUILayout.ObjectField("AddExcel", addNewExcelSpace, typeof(Object), true);
            addNewExcelSpaceList.Add(addNewExcelSpace);
            if (GUILayout.Button("Conver All Json", GUILayout.Width(70)))
            {
                ConvertSingleJson(i);
            }
            if (GUILayout.Button("Conver All Csharp", GUILayout.Width(70)))
            {
                ConvertSingleCSharp(i);
            }
            GUILayout.EndHorizontal();
        }
    }

    private void ConvertSingleJson(int tempIndex)
    {
        if (addNewExcelSpaceList[tempIndex] == null)
        {
            Debug.Log("Cannot be empty");
            return;
        }
        var convertItem = addNewExcelSpaceList[tempIndex];
        var tempPath = convertItem.GetObjectPath();
        SaveJson(tempPath, CommonTool.ConvertExcelToJson(tempPath));
    }

    private void ConvertSingleCSharp(int tempIndex)
    {
        if (addNewExcelSpaceList[tempIndex] == null)
        {
            Debug.Log("Cannot be empty");
            return;
        }
        var convertItem = addNewExcelSpaceList[tempIndex];
        var tempPath = convertItem.GetObjectPath();
        GenerateCSharpClassFromExcel(tempPath);
    }


    private void GenerateCSharpClassFromExcel(string excelFilePath)
    {
        Debug.Log(excelFilePath);
        // 获取文件名（不带扩展名）
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(excelFilePath);

        // 读取Excel文件
        using (var stream = File.Open(excelFilePath, FileMode.Open, FileAccess.Read))
        {
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet();
                DataTable dataTable = result.Tables[0];

                var classCode = $"using System.Collections.Generic;\n\n public class {fileNameWithoutExtension}\n{{\n";

                var columnNames = new List<string>();
                var columnTypes = new List<string>();

                // 读取第一行（参数名）和第二行（参数类型）
                foreach (DataColumn column in dataTable.Columns)
                {
                    columnNames.Add(dataTable.Rows[0][column.ColumnName].ToString());
                    columnTypes.Add(dataTable.Rows[2][column.ColumnName].ToString());
                }

                // 根据参数类型生成属性
                for (int i = 0; i < columnNames.Count; i++)
                {
                    string type = columnTypes[i];
                    string name = columnNames[i];

                    if (type.Equals("int"))
                    {
                        classCode += $"    public int {name} {{ get; set; }}\n";
                    }
                    else if (type.Equals("float"))
                    {
                        classCode += $"    public float {name} {{ get; set; }}\n";
                    }
                    else if (type.Equals("string"))
                    {
                        classCode += $"    public string {name} {{ get; set; }}\n";
                    }
                    else if (type.Contains("List<int>"))
                    {
                        classCode += $"    public List<int> {name} {{ get; set; }}\n";
                    }
                    // 其他类型可以按需扩展
                }

                classCode += "}\n";

                // 将生成的代码保存到文件
                string classFilePath = $"{csFolderPath}/{fileNameWithoutExtension}.cs";
                if (File.Exists(classFilePath))
                {
                    File.Delete(classFilePath);  // 删除文件
                }
                File.WriteAllText(classFilePath, classCode);
                AssetDatabase.Refresh();
            }
        }
    }



}
