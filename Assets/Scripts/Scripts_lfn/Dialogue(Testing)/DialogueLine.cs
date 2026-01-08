using System;
using System.Collections.Generic;   // ⭐ 必须加
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string id;
    public string nextId;
    public string speaker;
    public string portrait;
    public string text;
    public string audio;
    public string animTrigger;

    // 选项：key = 选中后跳转的id，value = 按钮上显示的文本
    public Dictionary<string, string> choices = new Dictionary<string, string>();
}