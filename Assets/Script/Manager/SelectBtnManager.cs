using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectBtnManager : MonoBehaviour
{
    [Header("UI引用")]
    [SerializeField] private Button backToTitle;
    [SerializeField] private Button nextSquadButton;
    [SerializeField] private Button previousSquadButton;
    [SerializeField] private TMP_InputField teamNameInput;

    private void Start()
    {
        InitializeButtons();
        UpdateButtonStates();
    }

    private void InitializeButtons()
    {
        // 返回标题按钮
        backToTitle.onClick.AddListener(OnBackToTitleClicked);

        // 下一个队伍按钮
        if (nextSquadButton != null)
        {
            nextSquadButton.onClick.AddListener(OnNextSquadClicked);
        }

        // 上一个队伍按钮
        if (previousSquadButton != null)
        {
            previousSquadButton.onClick.AddListener(OnPreviousSquadClicked);
        }

        // 队伍名称输入框变化监听
        if (teamNameInput != null)
        {
            teamNameInput.onValueChanged.AddListener(OnTeamNameChanged);

            // 初始设置当前队伍名称
            Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
            if (currentSquad != null)
            {
                teamNameInput.text = currentSquad.squadName;
            }
        }
    }

    private void OnBackToTitleClicked()
    {
        // 保存当前队伍（包含队伍名称）
        if (teamNameInput != null && !string.IsNullOrEmpty(teamNameInput.text))
        {
            SelectManager.Instance.SaveCurrentSquad(teamNameInput.text);
        }
        else
        {
            SelectManager.Instance.SaveCurrentSquad();
        }

        // 返回开始场景
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
    }

    private void OnNextSquadClicked()
    {
        bool switched = SelectManager.Instance.SwitchToNextSquad();
        if (switched)
        {
            // 更新队伍名称输入框
            Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
            if (teamNameInput != null && currentSquad != null)
            {
                teamNameInput.text = currentSquad.squadName;
            }

            UpdateButtonStates();
        }
    }

    private void OnPreviousSquadClicked()
    {
        bool switched = SelectManager.Instance.SwitchToLastSquad();
        if (switched)
        {
            // 更新队伍名称输入框
            Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
            if (teamNameInput != null && currentSquad != null)
            {
                teamNameInput.text = currentSquad.squadName;
            }

            UpdateButtonStates();
        }
    }

    private void OnTeamNameChanged(string newName)
    {
        // 队伍名称实时更新到当前队伍
        Squad currentSquad = SquadManager.Instance.GetCurrentSquad();
        if (currentSquad != null && !string.IsNullOrEmpty(newName))
        {
            currentSquad.squadName = newName;
        }
    }

    private void UpdateButtonStates()
    {
        if (nextSquadButton != null)
        {
            nextSquadButton.interactable = SquadManager.Instance.CanNextSquad();
        }

        if (previousSquadButton != null)
        {
            previousSquadButton.interactable = SquadManager.Instance.CanLastSquad();
        }
    }
}