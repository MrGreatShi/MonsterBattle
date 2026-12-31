using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class BattleSession : MonoBehaviour
{
    public static BattleSession Instance { get; private set; }
    private Vector3[] allyPositions = new Vector3[]
    {
        new Vector3(-3, 0, 0), // Position for the first monster
        new Vector3(-3, 0, 3),   // Position for the second monster
        new Vector3(-6, 0, 1.5f),  // Position for the third monster
        new Vector3(-3, 0, -3),   // Position for the fourth monster
        new Vector3(-6, 0, -1.5f)   // Position for the fifth monster
    };
    private Vector3[] enemyPositions = new Vector3[]
    {
        new Vector3(3, 0, 0), // Position for the first monster
        new Vector3(3, 0, 3),   // Position for the second monster
        new Vector3(6, 0, 1.5f),  // Position for the third monster
        new Vector3(3, 0, -3),   // Position for the fourth monster
        new Vector3(6, 0, -1.5f)   // Position for the fifth monster
    };
    public enum BattleState
    {
        Preparing,
        Start,
        RoundStart,
        ActionTurnStart,
        ActionTurn,
        ActionTurnEnd,
        RoundEnd,
        End,
        Completed
    }
    private BattleState currentState = BattleState.Preparing;
    private int roundsNum = 0;
    private Monster monsterInAction;
    private int skillId;
    private struct ActionInfo
    {
        public Monster actor;
        public int skillId;
        public Monster target;
    }
    Queue<ActionInfo> actionQueue = new Queue<ActionInfo>();
    private List<Monster> monstersInBattle;
    private ActionController actionController;
    public ActionController ActionController => actionController;
    private MonsterInfoWindow infoWindow;
    private BattleWindow battleWindow;
    [SerializeField] GameObject actSign;
    public Monster MonsterInAction => monsterInAction;
    private bool isMonsterActFinshed = false;
    private ResourceAcqHandler<GameObject> handler;
    public int monstersCount => monstersInBattle.Count;
    public Monster GetMonsterAtIndex(int index)
    {
        if(index < 0 || index >= monstersInBattle.Count)
        {
            Debug.LogError($"Index {index} is out of bounds for monstersInBattle.");
            return null;
        }
        return monstersInBattle[index];
    }
    public List<Monster> GetAllMonsters() => monstersInBattle;
    public List<Monster> GetAllMonsterAllies(bool isAlly) => monstersInBattle.FindAll(m => m.IsAlly == isAlly);
    public List<Monster> GetAllMonsterEnemies(bool isAlly) => monstersInBattle.FindAll(m => m.IsAlly != isAlly);
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    async void Start()
    {
        currentState = BattleState.Preparing;
        monstersInBattle = new List<Monster>();
        actionController = new ActionController();
        handler = new ResourceAcqHandler<GameObject>();
        await EquipmentGrowthSettings.LoadAsync();
        if (this == null) return;
        await ReadyForBattle();
        await StartBattle();
    }
    [SerializeField] private List<MonsterName> allymonsters = new List<MonsterName>(5);
    [SerializeField] private List<MonsterName> enemymonsters = new List<MonsterName>(5);
    async UniTask ReadyForBattle()
    {
        actSign.SetActive(false);

        for(int i = 0; i < 5; i++)
        {
            GameObject allyPrefab = await handler.LoadAsync(allymonsters[i].ToName());
            GameObject allyInstance = Instantiate(allyPrefab, allyPositions[i], Quaternion.identity);
            Monster allyMonster = allyInstance.GetComponent<Monster>();
            BuffManager.Instance.GetBuffHandler(allyMonster); // Ensure BuffHandler is created for the ally monster
            allyMonster.Init(0, true);
            monstersInBattle.Add(allyMonster);

            GameObject enemyPrefab = await handler.LoadAsync(enemymonsters[i].ToName());
            GameObject enemyInstance = Instantiate(enemyPrefab, enemyPositions[i], Quaternion.identity);
            Monster enemyMonster = enemyInstance.GetComponent<Monster>();
            BuffManager.Instance.GetBuffHandler(enemyMonster); // Ensure BuffHandler is created for the enemy monster
            enemyMonster.Init(0, false);
            monstersInBattle.Add(enemyMonster);
        }
        await UniTask.Delay(1000); // Simulate some preparation time
        // Load battle scene resources
        // Initialize battle state
        // Set up UI and other necessary components
        Debug.Log("Battle is ready to start!");
    }
    async UniTask StartBattle()
    {
        Debug.Log("Battle Started!");
        UIManager.Instance.Show("MonsterInfoWindow");
        UIManager.Instance.Show("DetailWindow");
        UIManager.Instance.Show("BattleWindow");
        while(battleWindow == null)
        {
            await UniTask.Delay(50); // Wait until the BattleWindow is available
            battleWindow = FindObjectOfType<BattleWindow>();
        }
        while(infoWindow == null)
        {
            await UniTask.Delay(100); // Wait until the MonsterInfoWindow is available
            infoWindow = FindObjectOfType<MonsterInfoWindow>();
        }
        BuffManager.Instance.Reset();
        SetBattleState(BattleState.Start);
        while (currentState != BattleState.Completed)
        {
            await CompleteCurrentState();
            ContinueBattle();
        }
        // Start the battle logic
        // This could involve spawning enemies, starting timers, etc.
    }
    public void ContinueBattle()
    {
        switch (currentState)
        {
            case BattleState.Start:
                SetBattleState(BattleState.RoundStart);
                break;
            case BattleState.RoundStart:
                SetBattleState(BattleState.ActionTurnStart);
                break;
            case BattleState.ActionTurnStart:
                if (monsterInAction == null)
                {
                    SetBattleState(BattleState.RoundEnd);
                    break;
                }
                SetBattleState(monsterInAction.IsAlive ? BattleState.ActionTurn : BattleState.ActionTurnEnd);
                break;
            case BattleState.ActionTurn:
                SetBattleState(BattleState.ActionTurnEnd);
                break;
            case BattleState.ActionTurnEnd:
                if (!actionController.IsFinished)
                {
                    SetBattleState(BattleState.ActionTurnStart);
                }
                else
                {
                    SetBattleState(BattleState.RoundEnd);
                }
                break;
            case BattleState.RoundEnd:
                SetBattleState(BattleState.RoundStart);
                break;
            case BattleState.End:
                SetBattleState(BattleState.Completed);
                break;
        }
    }

    public void SetBattleState(BattleState newState)
    {
        currentState = newState;
    }
    async UniTask CompleteCurrentState()
    {
        switch (currentState)
        {
            case BattleState.Start:
                Debug.Log("<color=green>[BattleSession] 战斗开始.</color>");
                EventBus.Instance.Publish<BattleStartEvent>(new BattleStartEvent());
                break;

            case BattleState.RoundStart:
                roundsNum++;
                actionController.ResetRound(monstersInBattle);
                Debug.Log($"<color=green>[BattleSession] 回合 --{roundsNum}-- 开始.</color>");
                battleWindow.UpdateRoundText(roundsNum);
                EventBus.Instance.Publish<RoundStartEvent>(new RoundStartEvent { roundNum = roundsNum });               
                break;

            case BattleState.ActionTurnStart:
                actionQueue.Clear();                
                actionController.Sort();    
                List<Monster> waitingMonsters = new List<Monster>(actionController.GetMonstersWaitingInRound());
                if(!actionController.GetNextMonsterInAction(out monsterInAction))
                {
                    Debug.LogWarning("No monster available for action turn.");
                    return;
                }
                Debug.Log($"<color=green>[BattleSession] --{monsterInAction.Name}-- 行动回合开始.</color>");
                isMonsterActFinshed = false;
                skillId = 0; // Default to no skill selected
                monsterInAction.StartActionTurn();
                EventBus.Instance.Publish<ActionTurnStartEvent>(new ActionTurnStartEvent { roundNum = roundsNum, monster = monsterInAction });
                // Start-of-turn effects can kill the actor before input is needed.
                if (monsterInAction.IsAlive)
                {
                    actSign.SetActive(true);
                    actSign.transform.position = monsterInAction.transform.position + new Vector3(0, 0.01f, 0);
                    UIManager.Instance.Show("MonsterSkillWindow");
                }               
                battleWindow.UpdateActionSequence(waitingMonsters);
                break;

            case BattleState.ActionTurn:
                await WaitForMonsterActionCompletion();
                UIManager.Instance.Hide("MonsterSkillWindow");
                if(actSign != null) actSign.SetActive(false);
                infoWindow.HideAllTargetIcons();
                break;

            case BattleState.ActionTurnEnd:
                Debug.Log($"<color=green>[BattleSession] --{monsterInAction.Name}-- 行动回合结束.</color>");
                EventBus.Instance.Publish<ActionTurnEndEvent>(new ActionTurnEndEvent { roundNum = roundsNum, monster = monsterInAction });
                break;

            case BattleState.RoundEnd:
                Debug.Log($"<color=green>[BattleSession] 回合 --{roundsNum}-- 结束.</color>");
                EventBus.Instance.Publish<RoundEndEvent>(new RoundEndEvent { roundNum = roundsNum });
                break;

            case BattleState.End:
                Debug.Log("<color=green>[BattleSession] 战斗结束.</color>");
                EventBus.Instance.Publish<BattleEndEvent>(new BattleEndEvent { isWin = false });
                break;
            case BattleState.Completed:
                Debug.Log("<color=green>[BattleSession] 战斗完成.</color>");
                break;

        }
        await WaitForAllActionsToComplete();
    }
    private UniTask WaitForMonsterActionCompletion()
    {
        return UniTask.WaitUntil(() => isMonsterActFinshed);
    }
    private async UniTask WaitForAllActionsToComplete()
    {
        await UniTask.Delay(50); // Wait for 50ms before checking again
        while(actionQueue.Count > 0)
        {
            ActionInfo action = actionQueue.Dequeue();
            await action.actor.Apply(action.skillId, action.target);
        }
    }
    public void ConfirmTarget(Monster target)
    {
        if(monsterInAction != null && monsterInAction.IsAlive && target != null)
        {
            actionQueue.Enqueue(new ActionInfo { actor = monsterInAction, skillId = skillId, target = target });
            // Here you would implement the logic for the monster to perform its action on the target
            // For example, applying damage, effects, etc.
            // After the action is performed, mark the action as finished
            isMonsterActFinshed = true;
        }
        else
        {
            Debug.LogWarning("Cannot confirm target without a living actor and a target.");
        }
    }
    public void UpdateMonsterTarget(int skillId)
    {
        this.skillId = skillId;
        SkillTargetType type = monsterInAction.GetSkillTargetType(skillId);
        infoWindow.UpdateTargetIcons(monsterInAction, type);
    }
    public void HandleMonsterDeath(Monster monster)
    {
        actionController.RemoveMonsterFromWaiting(monster);
        BuffManager.Instance.Clear(monster, true); // Clear buffs on death
        if(monster == monsterInAction)
        {
            isMonsterActFinshed = true; // End the current monster's action turn if it dies
        }
    }
    public void HandleMonsterRevive(Monster monster)
    {
        if(!monstersInBattle.Contains(monster))
        {
            Debug.LogWarning($"Monster {monster.Name} is not part of the battle. Cannot revive.");
            return;
        }
        actionController.AddMonsterToWaiting(monster);
    }
}

