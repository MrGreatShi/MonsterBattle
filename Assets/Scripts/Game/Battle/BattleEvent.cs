using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct BattleStartEvent
{
    
}
public struct BattleEndEvent
{
    public bool isWin;
}
public struct RoundStartEvent
{
    public int roundNum;
}
public struct RoundEndEvent
{
    public int roundNum;
}
public struct ActionTurnStartEvent
{
    public int roundNum;
    public Monster monster;
}
public struct ActionTurnEndEvent
{
    public int roundNum;
    public Monster monster;
}
