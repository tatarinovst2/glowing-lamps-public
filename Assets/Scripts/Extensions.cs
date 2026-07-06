using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public static class StringExtension
{
    public static string TryAddDot(this string thisString)
    {
        if (thisString.Length == 0)
        {
            return "";
        }

        bool isRichNow = false;

        string notRichString = "";

        foreach (char character in thisString)
        {
            if (character is '<' or '>')
            {
                isRichNow = !isRichNow;
            }

            if ((isRichNow == false) && (character != '>'))
            {
                notRichString += character;
            }
        }

        char lastCharacter = notRichString[notRichString.Length - 1];

        if ((lastCharacter != '.') && (lastCharacter != '?') && (lastCharacter != '!') && (lastCharacter != ' '))
        {
            thisString += '.';
        }

        return thisString;
    }
}

public static class EnumExtension
{
    public static State ToState(this ActionState thisActionState)
    {
        switch (thisActionState)
        {
            case ActionState.Walking:
                return State.Walking;

            case ActionState.Standing:
                return State.Standing;

            case ActionState.Running:
                return State.Running;

            case ActionState.GoingToCheck:
                return State.GoingToCheck;

            case ActionState.MovingBasedOnPlayer:
                return State.MovingBasedOnPlayer;

            case ActionState.AtCCTVComputer:
                return State.AtCCTVComputer;

            case ActionState.Sleeping:
                return State.Sleeping;

            case ActionState.Custom:
                return State.Custom;

            default:
                return State.Custom;
        }
    }

    public static bool IsBasicMovingState(this ActionState thisActionState)
    {
        if (thisActionState is ActionState.Walking or ActionState.Running)
        {
            return true;
        }

        return false;
    }

    public static bool IsBasicMovingState(this State thisActionState)
    {
        if (thisActionState is State.Walking or State.Running)
        {
            return true;
        }

        return false;
    }
}

public static class ListExtension
{
    public static List<GameObject> Shuffle(this List<GameObject> thisList)
    {
        List<GameObject> resultList = new List<GameObject>();

        while (thisList.Count > 0)
        {
            int randomInt = Random.Range(0, thisList.Count);
            resultList.Add(thisList[randomInt]);

            List<GameObject> newList = new List<GameObject>();

            for (int i = 0; i < thisList.Count; i++)
            {
                if (i != randomInt)
                {
                    newList.Add(thisList[i]);
                }
            }

            thisList = newList;
        }

        return resultList;
    }

    public static List<BotScript> Shuffle(this List<BotScript> thisList)
    {
        List<BotScript> resultList = new List<BotScript>();

        while (thisList.Count > 0)
        {
            int randomInt = Random.Range(0, thisList.Count);
            resultList.Add(thisList[randomInt]);

            List<BotScript> newList = new List<BotScript>();

            for (int i = 0; i < thisList.Count; i++)
            {
                if (i != randomInt)
                {
                    newList.Add(thisList[i]);
                }
            }

            thisList = newList;
        }

        return resultList;
    }
}

public static class AnimatorExtension
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool HasState(this Animator anim, string stateName, int layer = 0)
    {
        int stateID = Animator.StringToHash(stateName);
        return anim.HasState(layer, stateID);
    }
}
