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
    private List<Monster> monstersInBattle;
    private List<Monster> monstersWaitingInRound;
    private MonsterInfoWindow infoWindows;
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
        monstersWaitingInRound = new List<Monster>();
        handler = new ResourceAcqHandler<GameObject>();
        await ReadyForBattle();
        await StartBattle();
    }
    async UniTask ReadyForBattle()
    {
        actSign.SetActive(false);
        GameObject cube = await handler.LoadAsync("CubeMonster");
        GameObject sphere = await handler.LoadAsync("SphereMonster");
        for(int i = 0; i < 5; i++)
        {
            GameObject allyInstance = Random.GetRandomBool() ? Instantiate(cube, allyPositions[i], Quaternion.identity) : Instantiate(sphere, allyPositions[i], Quaternion.identity);
            Monster allyMonster = allyInstance.GetComponent<Monster>();
            BuffManager.Instance.GetBuffHandler(allyMonster); // Ensure BuffHandler is created for the ally monster
            allyMonster.Init(0, true);
            monstersInBattle.Add(allyMonster);

            GameObject enemyInstance = Random.GetRandomBool() ? Instantiate(cube, enemyPositions[i], Quaternion.identity) : Instantiate(sphere, enemyPositions[i], Quaternion.identity);
            Monster enemyMonster = enemyInstance.GetComponent<Monster>();
            BuffManager.Instance.GetBuffHandler(enemyMonster); // Ensure BuffHandler is created for the enemy monster
            enemyMonster.Init(0, false);
            monstersInBattle.Add(enemyMonster);
        }
        UIManager.Instance.Show("MonsterInfoWindow");
        await UniTask.Delay(1000); // Simulate some preparation time
        // Load battle scene resources
        // Initialize battle state
        // Set up UI and other necessary components
        Debug.Log("Battle is ready to start!");
    }
    async UniTask StartBattle()
    {
        Debug.Log("Battle Started!");
        infoWindows = FindObjectOfType<MonsterInfoWindow>();
        while(infoWindows == null)
        {
            await UniTask.Delay(100); // Wait until the MonsterInfoWindow is available
            infoWindows = FindObjectOfType<MonsterInfoWindow>();
        }
        BuffManager.Instance.Reset();
        await SetBattleState(BattleState.Start);
        // Start the battle logic
        // This could involve spawning enemies, starting timers, etc.
    }
    public async UniTask ContinueBattle()
    {
        await UniTask.Delay(1000);
        switch (currentState)
        {
            case BattleState.Start:
                await SetBattleState(BattleState.RoundStart);
                break;
            case BattleState.RoundStart:
                await SetBattleState(BattleState.ActionTurnStart);
                break;
            case BattleState.ActionTurnStart:
                await SetBattleState(BattleState.ActionTurn);
                break;
            case BattleState.ActionTurn:
                await SetBattleState(BattleState.ActionTurnEnd);
                break;
            case BattleState.ActionTurnEnd:
                if (monstersWaitingInRound.Count > 0)
                {
                    SortMonstersWaitingInRound();
                    await SetBattleState(BattleState.ActionTurnStart);
                }
                else
                {
                    await SetBattleState(BattleState.RoundEnd);
                }
                break;
            case BattleState.RoundEnd:
                await SetBattleState(BattleState.RoundStart);
                break;
            case BattleState.End:
                await SetBattleState(BattleState.Completed);
                break;
        }
    }

    async UniTask SetBattleState(BattleState newState)
    {
        currentState = newState;
        // Handle state-specific logic here
        switch (currentState)
        {
            case BattleState.Start:
                Debug.Log("<color=green>[BattleSession] 战斗开始.</color>");
                EventBus.Instance.Publish<BattleStartEvent>(new BattleStartEvent());
                await ContinueBattle();
                break;
            case BattleState.RoundStart:
                roundsNum++;
                Debug.Log($"<color=green>[BattleSession] 回合 --{roundsNum}-- 开始.</color>");
                EventBus.Instance.Publish<RoundStartEvent>(new RoundStartEvent { roundNum = roundsNum });
                ResetMonsterSequenceForNewRound();
                SortMonstersWaitingInRound();
                await ContinueBattle();
                break;
            case BattleState.ActionTurnStart:
                monsterInAction = monstersWaitingInRound[0];
                monstersWaitingInRound.RemoveAt(0);
                if(actSign != null)
                {
                    actSign.SetActive(true);
                }
                actSign.transform.position = monsterInAction.transform.position;
                Debug.Log($"<color=green>[BattleSession] --{monsterInAction.Name}-- 行动回合开始.</color>");
                monsterInAction.StartActionTurn();
                EventBus.Instance.Publish<ActionTurnStartEvent>(new ActionTurnStartEvent { roundNum = roundsNum, monster = monsterInAction });
                UIManager.Instance.Show("BattleWindow", monsterInAction.Name);
                skillId = 1; // Default to Skill 1
                isMonsterActFinshed = false;
                await ContinueBattle();
                break;
            case BattleState.ActionTurn:
                await WaitForMonsterActionCompletion();
                UIManager.Instance.Hide("BattleWindow");
                if(actSign != null)
                {
                    actSign.SetActive(false);
                }
                infoWindows.HideAllTargetIcons();
                await ContinueBattle();
                break;
            case BattleState.ActionTurnEnd:
                
                monsterInAction.EndActionTurn();
                Debug.Log($"<color=green>[BattleSession] --{monsterInAction.Name}-- 行动回合结束.</color>");
                EventBus.Instance.Publish<ActionTurnEndEvent>(new ActionTurnEndEvent { roundNum = roundsNum, monster = monsterInAction });
                await ContinueBattle();
                break;
            case BattleState.RoundEnd:
                Debug.Log($"<color=green>[BattleSession] 回合 --{roundsNum}-- 结束.</color>");
                EventBus.Instance.Publish<RoundEndEvent>(new RoundEndEvent { roundNum = roundsNum });
                await ContinueBattle();
                break;
            case BattleState.End:
                Debug.Log("<color=green>[BattleSession] 战斗结束.</color>");
                EventBus.Instance.Publish<BattleEndEvent>(new BattleEndEvent { isWin = false });
                await ContinueBattle();
                break;
            case BattleState.Completed:
                Debug.Log("<color=green>[BattleSession] 战斗完成.</color>");
                break;
        }
    }
    private void ResetMonsterSequenceForNewRound()
    {
        monstersWaitingInRound.Clear();
        for(int i = monstersInBattle.Count - 1; i >= 0; i--)
        {
            if(monstersInBattle[i].IsAlive)
            {
                monstersWaitingInRound.Add(monstersInBattle[i]);
            }
        }
    }
    private void SortMonstersWaitingInRound()
    {
        monstersWaitingInRound.Sort((a, b) =>
        {
            if(a.speed == b.speed)
            {
                if(a.health == b.health)
                {
                    return b.attack.CompareTo(a.attack); // They are equal in speed and health, bigger attack goes first
                }
                return b.health.CompareTo(a.health); // Sort in descending order of health, bigger health goes first
            }
            return b.speed.CompareTo(a.speed); // Sort in descending order of speed, bigger speed goes first
        });
    }
    private UniTask WaitForMonsterActionCompletion()
    {
        return UniTask.WaitUntil(() => isMonsterActFinshed);
    }
    public void ConfirmTarget(Monster target)
    {
        if(monsterInAction != null && target != null)
        {
            monsterInAction.ApplySkill(skillId, target);
            // Here you would implement the logic for the monster to perform its action on the target
            // For example, applying damage, effects, etc.
            // After the action is performed, mark the action as finished
            isMonsterActFinshed = true;
        }
        else
        {
            Debug.LogWarning("Either monsterInAction or target is null. Cannot confirm target.");
        }
    }
    public void UpdateMonsterTarget(int skillId)
    {
        this.skillId = skillId;
        SkillTargetType type = monsterInAction.GetSkillTargetType(skillId);
        for(int i = monstersInBattle.Count - 1; i >= 0; i--)
        {
            Monster monster = monstersInBattle[i];
            if(!monster.IsAlive) continue;
            if(monster == monsterInAction && type == SkillTargetType.Self)
            {   
                infoWindows.SetAsTarget(i, true);
            } 
            else if(monsterInAction.IsHostile(monster) && type == SkillTargetType.Enemy)
            {
                infoWindows.SetAsTarget(i,true);
            }
            else if(!monsterInAction.IsHostile(monster) && type == SkillTargetType.Ally)
            {
                infoWindows.SetAsTarget(i, true);
            }
            else
            {
                infoWindows.SetAsTarget(i, false);
            }
        }
    }
}
