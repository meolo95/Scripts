#if UNITY_EDITOR


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEditor;
using System;
using UnityEngine.Networking;
using System.Linq;

public class SimpleJsonMaker : MonoBehaviour
{
    public KeywordList myData;

    public KeywordList keywordList;

    public KeywordList enteredList;

    public UIToolTipList uiTooltipList;

    public RelicsList relicsList;

    public PropertySO propertySO;

    public PropertySO debuffSO;

    public PropertySO createdSO;

    public BuffList buffList;

    public EnemyProperties enemyProperties;

    public EnemyBehavior[] behaviors;


    private void Awake()
    {
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            //ExportToCSVForRelic();
            //ExportToCSVForCard(propertySO, "CardsData");
            //ExportToCSVForEnemy();
            //ExportToCSVForRelic();
            //ExportToCSVForBuff();
            //ExportToCSV();
            //Maker();

#if UNITY_EDITOR
            //ExportToJsonForLocalization();
            //ExportEventsToJsonForLocalization();

            //AssignAddCardKeys();
            //AssignLocalizationKeys();
            //AssignBehaviorKeys();
            //AssignEnemyKeys();
            //Temper();
            //Temperer();
            //ImportCSV();

#endif
        }
    }

    public void Maker()
    {
        for (int i = 0; i < keywordList.keywords.Length; i++)
        {
            enteredList.keywords[i].frontImage = keywordList.keywords[i].frontImage;

#if UNITY_EDITOR
            EditorUtility.SetDirty(enteredList);
#endif


        }
    }

    private void ImportCSV()
    {
        // CSV 파일 경로 (Assets 폴더 내부)
        string filePath = Path.Combine(Application.dataPath, "None.csv");
        if (!File.Exists(filePath))
        {
            Debug.LogError("CSV 파일을 찾을 수 없습니다: " + filePath);
            return;
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length <= 1)
        {
            Debug.LogError("CSV 파일에 데이터가 없습니다.");
            return;
        }

        List<TooltipContent> tooltipContents = new List<TooltipContent>();

        // 첫 번째 줄은 헤더이므로 건너뜁니다.
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // ParseCsvLine을 이용해 줄을 파싱
            string[] parts = ParseCsvLine(line);

            if (parts.Length < 2)
            {
                Debug.LogWarning("라인 포맷 오류, 건너뜀: " + line);
                continue;
            }

            TooltipContent content = new TooltipContent
            {
                header = parts[0].Trim(),
                content = parts[1].Trim().Replace("\\n", "\n") // 개행 처리
            };

            tooltipContents.Add(content);
        }


        // 기존 keywordList에 데이터를 할당
        enteredList.keywords = tooltipContents.ToArray();

#if UNITY_EDITOR
        EditorUtility.SetDirty(enteredList);
#endif

        Debug.Log("CSV에서 " + tooltipContents.Count + "개의 항목을 keywordList에 할당했습니다.");
    }

    // CSV 한 줄을 파싱하는 메서드 (큰따옴표 내 쉼표 처리 포함)
    private string[] ParseCsvLine(string line)
    {
        List<string> parts = new List<string>();
        bool insideQuotes = false;
        string currentPart = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (insideQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    // 연속된 큰따옴표는 하나의 큰따옴표로 간주
                    currentPart += '"';
                    i++; // 다음 큰따옴표 건너뜀
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                parts.Add(currentPart);
                currentPart = "";
            }
            else
            {
                currentPart += c;
            }
        }

        if (currentPart.Length > 0)
        {
            parts.Add(currentPart);
        }

        return parts.ToArray();
    }



    // ScriptableObject를 JSON으로 변환하여 파일에 저장
    public void SaveToJson()
    {
        if (myData == null)
        {
            Debug.LogError("MyData is not assigned!");
            return;
        }

        // ScriptableObject를 JSON 문자열로 변환
        string json = JsonUtility.ToJson(myData, true);

        // 파일 경로 설정 (Assets/Resources 폴더에 저장)
        string filePath = Path.Combine(Application.dataPath, "Resources", "MyData.json");

        // 파일에 JSON 문자열 저장
        File.WriteAllText(filePath, json);

        Debug.Log("ScriptableObject saved to JSON file at: " + filePath);
    }

    // JSON 파일을 ScriptableObject로 변환
    public void LoadFromJson()
    {
        // 파일 경로 설정 (Assets/Resources 폴더에서 JSON 파일 읽기)
        string filePath = Path.Combine(Application.dataPath, "Resources", "MyData.json");

        if (!File.Exists(filePath))
        {
            Debug.LogError("File does not exist at: " + filePath);
            return;
        }

        // JSON 문자열 읽기
        string json = File.ReadAllText(filePath);

        // JSON 문자열을 ScriptableObject로 변환
        JsonUtility.FromJsonOverwrite(json, myData);

        Debug.Log("ScriptableObject loaded from JSON file.");
    }

    public void ExportToCSV()
    {
        if (keywordList == null || keywordList.keywords == null || keywordList.keywords.Length == 0)
        {
            Debug.LogError("KeywordList is empty or not assigned!");
            return;
        }

        // CSV 파일 경로 설정 (Assets 폴더 내부)
        string filePath = Path.Combine(Application.dataPath, "KeywordsExport.csv");

        StringBuilder csvContent = new StringBuilder();

        // 헤더 추가
        csvContent.AppendLine("Header,Description");

        // 데이터 추가
        foreach (var keyword in keywordList.keywords)
        {
            string header = keyword.header.Replace(",", " ");  // 쉼표로 인한 오류 방지
            string description = keyword.content.Replace(",", " ");
            csvContent.AppendLine($"{header},{description}");
        }

        // CSV 파일로 저장
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);

        Debug.Log("CSV Exported to: " + filePath);
    }

    public void ExportToCSVForRelic()
    {
        if (relicsList == null || relicsList.relics == null || relicsList.relics.Length == 0)
        {
            Debug.LogError("RelicsList is empty or not assigned!");
            return;
        }

        StringBuilder csvContent = new StringBuilder();
        csvContent.AppendLine("Name,Tier,Description,RelicNumber");

        foreach (var relic in relicsList.relics)
        {
            string name = relic.name.Replace(",", " ");  // CSV 깨짐 방지
            csvContent.AppendLine($"{name},{relic.Tier},{relic.relicNumber},{relic.volume}");
        }

        // CSV 파일로 저장
        string filePath = Path.Combine(Application.dataPath, "RelicsData.csv");
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);

        Debug.Log(" CSV Exported to: " + filePath);
    }

    public void ExportToCSVForCard(PropertySO propertySO, string fileName)
    {
        if (propertySO == null || propertySO.Property == null || propertySO.Property.Length == 0)
        {
            Debug.LogError("PropertySO가 비어있거나 할당되지 않았습니다!");
            return;
        }

        StringBuilder csvContent = new StringBuilder();
        csvContent.AppendLine("Name,Tier,ElementType,Cost,DrawActive,PrivateDescription,targetActive");

        foreach (var prop in propertySO.Property)
        {
            string name = prop.Name.Replace(",", " ");  // 쉼표 제거
            string drawActive = prop.DrawActive ? "TRUE" : "FALSE";
            string elementType = prop.cardElemental.ToString(); // Enum 변환
            string targetAct = prop.targetActive.ToString();


            var pairSet = prop.pairs[prop.enforce].pairSet;
            List<string> values = new List<string>();
            for (int i = 0; i < pairSet.Length; i++)
            {
                values.Add(pairSet[i].Value.ToString());
            }

            string valuesString = string.Join(",", values);

            csvContent.AppendLine($"{name},{prop.Tier},{elementType},{prop.Cost},{drawActive},{targetAct}");
        }

        string filePath = Path.Combine(Application.dataPath, fileName + "PropertyData.csv");
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);

        Debug.Log(" CSV Exported to: " + filePath);
    }


    public void ExportToCSVForBuff()
    {
        if (buffList == null || buffList.buffs == null || buffList.buffs.Length == 0)
        {
            Debug.LogError("BuffList가 비어있거나 할당되지 않았습니다!");
            return;
        }

        StringBuilder csvContent = new StringBuilder();
        csvContent.AppendLine("Header,Description");

        foreach (var buff in buffList.buffs)
        {
            if (buff.description == null)
                continue;

            string header = buff.description.header.Replace(",", " ");  // 쉼표 제거
            string description = buff.description.description.Replace(",", " ");

            csvContent.AppendLine($"{header},{description}");
        }

        string filePath = Path.Combine(Application.dataPath, "BuffData.csv");
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);

        Debug.Log(" Buff CSV Exported to: " + filePath);
    }

    public void ExportToCSVForEnemy()
    {
        if (enemyProperties == null || enemyProperties.enemyProperty == null || enemyProperties.enemyProperty.Length == 0)
        {
            Debug.LogError("EnemyProperties가 비어있거나 할당되지 않았습니다!");
            return;
        }

        StringBuilder csvContent = new StringBuilder();
        csvContent.AppendLine("Name,Tier,HP,DealAmount,Rate,ElementType,ProtectionValue,Value,Position,Description,EnemyNumber");

        foreach (var enemy in enemyProperties.enemyProperty)
        {
            string name = enemy.Name.Replace(",", " ");  // 쉼표를 제거하여 CSV 오류 방지
            string tier = enemy.tier.ToString();
            string hp = enemy.HP.ToString();
            string dealAmount = enemy.DealAmount.ToString();
            string rate = enemy.Rate.ToString("F2");  // 소수점 두 자리까지 표시
            string elementType = enemy.ElementType.ToString();
            string protectionValue = enemy.ProtectionValue.ToString();
            string value = enemy.Value.ToString();
            string position = enemy.position.ToString();
            string description = enemy.description.Replace(",", " "); // 설명에 쉼표가 있으면 제거
            string enemyNumber = enemy.EnemyNumber.ToString();
            string volume = enemy.volume.ToString();

            csvContent.AppendLine($"{name},{tier},{hp},{dealAmount},{rate},{elementType},{protectionValue},{value},{position},{description},{enemyNumber},{volume}");
        }

        string filePath = Path.Combine(Application.dataPath, "EnemyProperties.csv");
        File.WriteAllText(filePath, csvContent.ToString(), Encoding.UTF8);

        Debug.Log(" Enemy Properties CSV Exported to: " + filePath);
    }


    public List<EventScript> allEvents = new List<EventScript>();


    void LoadEventScripts()
    {
        allEvents.Clear();
        string folderPath = "Assets/TempScript";
        string[] guids = AssetDatabase.FindAssets("t:EventScript", new[] { folderPath });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            EventScript asset = AssetDatabase.LoadAssetAtPath<EventScript>(path);
            if (asset != null)
                allEvents.Add(asset);
        }

        Debug.Log($" {allEvents.Count}개의 EventScript를 불러왔습니다.");
    }

    public void ExportEventsToJsonForLocalization()
    {
        Dictionary<string, string> localizationData = new Dictionary<string, string>();


       
    }
    string EscapeCsv(string input)
    {
        if (input == null) return "\"\"";
        return $"\"{input.Replace("\"", "\"\"")}\"";
    }


    public void Temperer()
    {
        Dictionary<string, string> localizationData = new Dictionary<string, string>();

        if (propertySO != null && propertySO.Property != null)
        {
            foreach (var prop in propertySO.Property)
            {
                string keyBase = $"Card-{prop.cardNumber:D3}";
                //localizationData[$"{keyBase}-Name"] = prop.Name;
            }
        }



        StringBuilder csvData = new StringBuilder();
        csvData.AppendLine("Key,Value"); // 첫 번째 줄에 "Key,Value" 추가

        // Dictionary에 있는 데이터를 CSV 형식으로 변환
        foreach (var entry in localizationData)
        {
            csvData.AppendLine($"\"{entry.Key}\",\"{entry.Value}\"");
        }


        string filePath = Path.Combine(Application.dataPath, "CardAddData.csv");

        // CSV 파일 저장
        File.WriteAllText(filePath, csvData.ToString(), Encoding.UTF8);

        Debug.Log("Localization CSV Exported to: " + filePath);
    }

    public void Temper()
    {
        Dictionary<string, string> localizationData = new Dictionary<string, string>();
        if (behaviors != null)
        {
            for (int i = 0; i < behaviors.Length; i++)
            {
                string keyBase = $"EnemyBehavior-{behaviors[i].name}";

                for (int j = 0; j < behaviors[i].AttackActives.Length; j++)
                {
                    var word = behaviors[i].AttackActives[j];

                    localizationData[$"{keyBase}-AttackActives-{j:D3}-Header"] = word.Header;
                    localizationData[$"{keyBase}-AttackActives-{j:D3}-Description"] = word.PrivateDescription;
                }

                var temp = behaviors[i].ShieldActives;

                localizationData[$"{keyBase}-ShieldActives-Header"] = temp.Header;
                localizationData[$"{keyBase}-ShieldActives-Description"] = temp.PrivateDescription;


                temp = behaviors[i].CurseActives;

                localizationData[$"{keyBase}-CurseActives-Header"] = temp.Header;
                localizationData[$"{keyBase}-CurseActives-Description"] = temp.PrivateDescription;

                temp = behaviors[i].BlessActives;

                localizationData[$"{keyBase}-BlessActives-Header"] = temp.Header;
                localizationData[$"{keyBase}-BlessActives-Description"] = temp.PrivateDescription;

                temp = behaviors[i].AttackHybridActives;

                localizationData[$"{keyBase}-AttackHybridActives-Header"] = temp.Header;
                localizationData[$"{keyBase}-AttackHybridActives-Description"] = temp.PrivateDescription;

                temp = behaviors[i].ShieldHybridActives;

                localizationData[$"{keyBase}-ShieldHybridActives-Header"] = temp.Header;
                localizationData[$"{keyBase}-ShieldHybridActives-Description"] = temp.PrivateDescription;

                for (int j = 0; j < behaviors[i].MeleeActives.Length; j++)
                {
                    var word = behaviors[i].MeleeActives[j];

                    localizationData[$"{keyBase}-MeleeActives-{j:D3}-Header"] = word.Header;
                    localizationData[$"{keyBase}-MeleeActives-{j:D3}-Description"] = word.PrivateDescription;
                }

                // var word = behaviors[i];
                //string keyBase = $"UIKeyword-{i:D3}";

                //localizationData[$"{keyBase}-Header"] = word.name;
                //localizationData[$"{keyBase}-Description"] = word.description;
            }
        }

        StringBuilder csvData = new StringBuilder();
        csvData.AppendLine("Key,Value"); // 첫 번째 줄에 "Key,Value" 추가

        // Dictionary에 있는 데이터를 CSV 형식으로 변환
        foreach (var entry in localizationData)
        {
            csvData.AppendLine($"\"{entry.Key}\",\"{entry.Value}\"");
        }


        string filePath = Path.Combine(Application.dataPath, "EnemyBehaviorData.csv");

        // CSV 파일 저장
        File.WriteAllText(filePath, csvData.ToString(), Encoding.UTF8);

        Debug.Log("Localization CSV Exported to: " + filePath);
    }


    public void ExportToJsonForLocalization()
    {
        Dictionary<string, string> localizationData = new Dictionary<string, string>();

        if (keywordList != null && keywordList.keywords != null)
        {
            for (int i = 0; i < keywordList.keywords.Length; i++)
            {
                var word = keywordList.keywords[i];
                string keyBase = $"Keyword-{i:D3}";

                localizationData[$"{keyBase}-Header"] = word.header;
                localizationData[$"{keyBase}-Description"] = word.content;
            }
        }

        if (uiTooltipList != null && uiTooltipList.UiTooltips != null)
        {
            for (int i = 0; i < uiTooltipList.UiTooltips.Length; i++)
            {
                var word = uiTooltipList.UiTooltips[i];
                string keyBase = $"UIKeyword-{i:D3}";

                localizationData[$"{keyBase}-Header"] = word.header;
                localizationData[$"{keyBase}-Description"] = word.content;
            }
        }

        // 카드 데이터 처리
        if (propertySO != null && propertySO.Property != null)
        {
            foreach (var prop in propertySO.Property)
            {
                string keyBase = $"Card-{prop.cardNumber:D3}";
                localizationData[$"{keyBase}-Name"] = prop.Name;
            }
        }

        if (debuffSO != null && debuffSO.Property != null)
        {
            foreach (var prop in debuffSO.Property)
            {
                string keyBase = $"CardDebuff-{prop.cardNumber:D3}";
                localizationData[$"{keyBase}-Name"] = prop.Name;
            }
        }

        if (createdSO != null && createdSO.Property != null)
        {
            foreach (var prop in createdSO.Property)
            {
                string keyBase = $"CardCreated-{prop.cardNumber:D3}";
                localizationData[$"{keyBase}-Name"] = prop.Name;
            }
        }

        // 유물 데이터 처리
        if (relicsList != null && relicsList.relics != null)
        {
            foreach (var relic in relicsList.relics)
            {
                string keyBase = $"Relic-{relic.relicNumber:D3}";
                localizationData[$"{keyBase}-Name"] = relic.name;
            }
        }

        // 적 데이터 처리
        if (enemyProperties != null && enemyProperties.enemyProperty != null)
        {
            foreach (var enemy in enemyProperties.enemyProperty)
            {
                string keyBase = $"Enemy-{enemy.EnemyNumber:D3}";
                localizationData[$"{keyBase}-Name"] = enemy.Name;
                localizationData[$"{keyBase}-Description"] = enemy.description;
            }
        }

        if (buffList != null && buffList.buffs != null)
        {
            foreach (var buff in buffList.buffs)
            {
                string keyBase = $"Buff-{buff.BuffKey:D3}";
                localizationData[$"{keyBase}-Name"] = buff.description.header;
                localizationData[$"{keyBase}-Description"] = buff.description.description;
            }
        }


        StringBuilder csvData = new StringBuilder();
        csvData.AppendLine("Key,Value"); // 첫 번째 줄에 "Key,Value" 추가

        // Dictionary에 있는 데이터를 CSV 형식으로 변환
        foreach (var entry in localizationData)
        {
            csvData.AppendLine($"\"{entry.Key}\",\"{entry.Value}\"");
        }


        string filePath = Path.Combine(Application.dataPath, "LocalizationData.csv");

        // CSV 파일 저장
        File.WriteAllText(filePath, csvData.ToString(), Encoding.UTF8);

        Debug.Log("Localization CSV Exported to: " + filePath);


        // JSON 저장
        //string filePath = Path.Combine(Application.dataPath, "LocalizationData.json");
        //File.WriteAllText(filePath, JsonConvert.SerializeObject(localizationData, Formatting.Indented), Encoding.UTF8);

        //Debug.Log("Localization JSON Exported to: " + filePath);
    }



    public void AssignLocalizationKeys()
    {
        AssignEventKeys();
        AssignKeywordKeys();
        AssignCardKeys();
        AssignRelicKeys();
        AssignEnemyKeys();
        AssignBuffKeys();

        Debug.Log("All localization keys assigned to SOs.");
    }


    private void AssignEventKeys()
    {
    }

    private void AssignKeywordKeys()
    {
        if (keywordList != null && keywordList.keywords != null)
        {
            for (int i = 0; i < keywordList.keywords.Length; i++)
            {
                string keyBase = $"Keyword-{i:D3}";
                keywordList.keywords[i].header = $"{keyBase}-Header";
                keywordList.keywords[i].content = $"{keyBase}-Description";
            }

            EditorUtility.SetDirty(keywordList);
        }

        if (uiTooltipList != null && uiTooltipList.UiTooltips != null)
        {
            for (int i = 0; i < uiTooltipList.UiTooltips.Length; i++)
            {
                string keyBase = $"UIKeyword-{i:D3}";
                uiTooltipList.UiTooltips[i].header = $"{keyBase}-Header";
                uiTooltipList.UiTooltips[i].content = $"{keyBase}-Description";
            }

            EditorUtility.SetDirty(uiTooltipList);
        }
    }

    private void AssignCardKeys()
    {
        if (propertySO != null && propertySO.Property != null)
        {
            foreach (var prop in propertySO.Property)
            {
                string keyBase = $"Card-{prop.cardNumber:D3}";
            }

            EditorUtility.SetDirty(propertySO);
        }

        if (debuffSO != null && debuffSO.Property != null)
        {
            foreach (var prop in debuffSO.Property)
            {
                string keyBase = $"CardDebuff-{prop.cardNumber:D3}";
            }

            EditorUtility.SetDirty(debuffSO);
        }

        if (createdSO != null && createdSO.Property != null)
        {
            foreach (var prop in createdSO.Property)
            {
                string keyBase = $"CardCreated-{prop.cardNumber:D3}";
            }

            EditorUtility.SetDirty(createdSO);
        }
    }

    private void AssignAddCardKeys()
    {
        if (propertySO != null && propertySO.Property != null)
        {
            foreach (var prop in propertySO.Property)
            {
                string keyBase = $"Card-{prop.cardNumber:D3}";
                EditorUtility.SetDirty(prop);
            }

            EditorUtility.SetDirty(propertySO);
        }
    }


    private void AssignRelicKeys()
    {
        if (relicsList != null && relicsList.relics != null)
        {
            foreach (var relic in relicsList.relics)
            {
                string keyBase = $"Relic-{relic.relicNumber:D3}";
                relic.name = $"{keyBase}-Name";
            }

            EditorUtility.SetDirty(relicsList);
        }
    }

    private void AssignEnemyKeys()
    {
        if (enemyProperties != null && enemyProperties.enemyProperty != null)
        {
            foreach (var enemy in enemyProperties.enemyProperty)
            {
                string keyBase = $"Enemy-{enemy.EnemyNumber:D3}";
                enemy.Name = $"{keyBase}-Name";
                enemy.description = $"{keyBase}-Description";

                EditorUtility.SetDirty(enemy);
            }

        }
    }

    private void AssignBuffKeys()
    {
        if (buffList != null && buffList.buffs != null)
        {
            foreach (var buff in buffList.buffs)
            {
                string keyBase = $"Buff-{buff.BuffKey:D3}";
                buff.description.header = $"{keyBase}-Name";
                buff.description.description = $"{keyBase}-Description";
            }

            EditorUtility.SetDirty(buffList);
        }
    }

    private void AssignBehaviorKeys()
    {
        if (behaviors != null)
        {
            for (int i = 0; i < behaviors.Length; i++)
            {
                
                string keyBase = $"EnemyBehavior-{behaviors[i].name}";

                


                EditorUtility.SetDirty(behaviors[i]);
            }
        }
    }



}

#endif