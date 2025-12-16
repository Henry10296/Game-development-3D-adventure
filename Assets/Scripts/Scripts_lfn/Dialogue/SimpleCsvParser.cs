using System.Collections.Generic;

public static class SimpleCsvParser
{
    public static Dictionary<string, DialogueLine> Parse(string csvText)
    {
        var dict = new Dictionary<string, DialogueLine>();

        // 兼容 Windows \r\n
        var rows = csvText.Split('\n');

        // 第一行是表头
        for (int i = 1; i < rows.Length; i++)
        {
            string row = rows[i];
            if (string.IsNullOrWhiteSpace(row)) continue;

            // 去掉行尾 \r
            row = row.Replace("\r", "").Trim();
            if (row.Length == 0) continue;

            // 简单切割：要求你的 CSV 文本字段里不要包含英文逗号
            string[] cols = row.Split(',');

            // 至少要有 5 列：id,nextId,speaker,portrait,text
            if (cols.Length < 5) continue;

            // 每一列都 Trim，防止 " D3" / "D3 " / "D3\r"
            string GetCol(int idx) => idx < cols.Length ? (cols[idx] ?? "").Replace("\r", "").Trim() : "";

            DialogueLine dl = new DialogueLine();
            dl.id = GetCol(0);
            dl.nextId = GetCol(1);
            dl.speaker = GetCol(2);
            dl.portrait = GetCol(3);
            dl.text = GetCol(4);
            dl.audio = GetCol(5);
            dl.animTrigger = GetCol(6);

            string choicesRaw = GetCol(7);
            if (!string.IsNullOrEmpty(choicesRaw))
                dl.choices = ParseChoices(choicesRaw);

            if (!string.IsNullOrEmpty(dl.id) && !dict.ContainsKey(dl.id))
                dict.Add(dl.id, dl);
        }

        return dict;
    }

    private static Dictionary<string, string> ParseChoices(string text)
    {
        // 格式：D3_A:Go...;D3_B:Charge...
        var result = new Dictionary<string, string>();
        text = (text ?? "").Replace("\r", "").Trim();

        var pairs = text.Split(';');
        foreach (var p0 in pairs)
        {
            var p = (p0 ?? "").Trim();
            if (p.Length == 0) continue;

            var kv = p.Split(':');
            if (kv.Length != 2) continue;

            string id = (kv[0] ?? "").Trim();
            string label = (kv[1] ?? "").Trim();

            if (id.Length == 0) continue;
            if (!result.ContainsKey(id))
                result.Add(id, label);
        }
        return result;
    }
}
