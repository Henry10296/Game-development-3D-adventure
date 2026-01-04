using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("场景名称设置")]
    [Tooltip("在 Unity 的 Build Settings 中确保这些场景已添加")]
    public string scene1Name;
    public string scene2Name;
    public string scene3Name;
    public string scene4Name;

    /// <summary>
    /// 开始游戏：通常跳转到第一个关卡
    /// </summary>
    public void StartGame()
    {
        if (!string.IsNullOrEmpty(scene1Name))
        {
            SceneManager.LoadScene(scene1Name);
        }
        else
        {
            Debug.LogWarning("未设置场景 1 的名称！");
        }
    }

    /// <summary>
    /// 跳转到场景 1
    /// </summary>
    public void LoadScene1() => LoadNamedScene(scene1Name);

    /// <summary>
    /// 跳转到场景 2
    /// </summary>
    public void LoadScene2() => LoadNamedScene(scene2Name);

    /// <summary>
    /// 跳转到场景 3
    /// </summary>
    public void LoadScene3() => LoadNamedScene(scene3Name);

    /// <summary>
    /// 跳转到场景 4
    /// </summary>
    public void LoadScene4() => LoadNamedScene(scene4Name);

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("正在退出游戏...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 在编辑器中停止运行
#else
            Application.Quit(); // 在打包后的程序中退出
#endif
    }

    // 内部私有方法，用于检查名称并跳转
    private void LoadNamedScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("跳转失败：场景名称为空，请在 Inspector 面板中检查变量。");
        }
    }
}