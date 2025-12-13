using System.Collections.Generic;

public static class SimpleCsvParser
{
    // 解析 CSV 文件文本，返回 <id, DialogueLine>
    public static Dictionary<string, DialogueLine> Parse(string csvText)
    {
        var dict = new Dictionary<string, DialogueLine>();
        var lines = csvText.Split('\n');

        // 第一行是标题，跳过
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // 简单切割：要求你的 CSV 中不要包含英文逗号
            string[] cols = line.Split(',');

            if (cols.Length < 5)
                continue; // 防止空行或格式错误

            DialogueLine dl = new DialogueLine();

            dl.id = cols[0];
            dl.nextId = cols[1];
            dl.speaker = cols[2];
            dl.portrait = cols[3];
            dl.text = cols[4];

            // 如果有音频（可选）
            if (cols.Length > 5) dl.audio = cols[5];

            // 如果有动画触发（可选）
            if (cols.Length > 6) dl.animTrigger = cols[6];

            // 如果有 choices（可选）
            if (cols.Length > 7 && !string.IsNullOrEmpty(cols[7]))
            {
                dl.choices = ParseChoices(cols[7]);
            }

            // 放入字典
            if (!dict.ContainsKey(dl.id))
                dict.Add(dl.id, dl);
        }

        return dict;
    }

    private static Dictionary<string, string> ParseChoices(string text)
    {
        // 示例格式：D3_A:去问路人;D3_B:直接闯进去
        var result = new Dictionary<string, string>();
        var pairs = text.Split(';');

        foreach (var p in pairs)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            var kv = p.Split(':');
            if (kv.Length == 2)
                result.Add(kv[0], kv[1]);
        }

        return result;
    }
}