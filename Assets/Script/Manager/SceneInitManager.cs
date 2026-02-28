using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneInitManager : MonoBehaviour
{
    public static SceneInitManager Instance { get; private set; }

    // 游戏场景棋子预制件
    [SerializeField] private GameObject piecePrefab;
    // 游戏场景测试玩家预制件
    [SerializeField] private GameObject playerPrefab;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("场景加载完成: " + scene.name);

        switch (scene.name)
        {
            case "SelectScene":
                SelectSceneInit();
                break;
            case "StartScene":
                StartSceneInit();
                break;
            case "GameScene":
                // 只做基础设置，不立即生成棋子
                GameSceneBasicSetup();
                break;
        }
    }

    private void SelectSceneInit()
    {
        var costText = GameObject.Find("Cost")?.GetComponent<TextMeshProUGUI>();
        if (costText != null)
        {
            SelectManager.Instance.currentScoreText = costText;
        }

        var selectArea = GameObject.Find("ChooseArea")?.GetComponent<RectTransform>();
        if (selectArea != null)
        {
            SelectManager.Instance.selectArea = selectArea;
        }

        // 加载当前队伍到选择界面
        Squad currentSquad = SquadManager.Instance?.GetCurrentSquad();
        if (currentSquad != null)
        {
            SelectManager.Instance.LoadSquadToSelection(currentSquad);
        }
    }

    private void StartSceneInit()
    {
        var prepareBtn = GameObject.Find("PrepareBtn")?.GetComponent<Button>();
        if (prepareBtn != null)
        {
            prepareBtn.onClick.AddListener(() => SceneManager.LoadScene("SelectScene"));
        }

        var startBtn = GameObject.Find("StartBtn")?.GetComponent<Button>();
        if (startBtn != null)
        {
            startBtn.onClick.AddListener(() => SceneManager.LoadScene("GameScene"));
        }
    }

    private void GameSceneBasicSetup()
    {
        // 只创建玩家对象，不处理初始化逻辑
        CreateTestPlayers();
    }

    private void CreateTestPlayers()
    {
        // 创建玩家1
        GameObject player1 = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        player1.GetComponent<NetworkPlayerManager>().playerID = 0;

        // 创建玩家2
        GameObject player2 = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        player2.GetComponent<NetworkPlayerManager>().playerID = 1;

        Debug.Log("测试玩家已创建，等待GameManager初始化游戏");
    }
}