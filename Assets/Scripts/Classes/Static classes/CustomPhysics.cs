using System.Collections;
using System.Collections.Generic;
using Kit.Weapons;
using UnityEngine;

public static class CustomPhysics
{
    public static Vector2 ReturnOtherUp(HumanoidScript throwerScript, Vector2 target, bool isWeaponObject = false)
    {
        float upMoved = 1f;
        bool firstTime = true;

        int cycles = 5;

        if (isWeaponObject)
        {
            cycles = 1;
        }

        for (int i = 0; i < cycles; i++)
        {
            Vector2 parabolaTarget2 = target;
            Vector2 parabolaStart = new Vector2(throwerScript.Position().x + 0.2f, throwerScript.Position().y - 0.2f);

            if (PlayerScript.Instance.IsFlipped)
            {
                parabolaStart = new Vector2(throwerScript.Position().x - 0.2f, throwerScript.Position().y - 0.2f);
            }

            float yOther3 = parabolaTarget2.y + upMoved;

            if (isWeaponObject)
            {
                yOther3 = (parabolaTarget2.y + parabolaStart.y) / 2f + 0.2f;
            }

            Vector2 savedStart = parabolaStart;
            Vector2 parabolaOther3 = new Vector2((parabolaTarget2.x + parabolaStart.x) / 2f, yOther3);

            parabolaStart = new Vector2(0f, 0f);
            parabolaTarget2 = parabolaTarget2 - savedStart;
            parabolaOther3 = parabolaOther3 - savedStart;

            float a = (parabolaTarget2.y - ((parabolaOther3.y * parabolaTarget2.x) / parabolaOther3.x)) / ((parabolaTarget2.x * parabolaTarget2.x) - (parabolaOther3.x * parabolaTarget2.x));
            float b = (parabolaOther3.y / parabolaOther3.x) - (a * parabolaOther3.x);

            bool blocked = false;

            if (parabolaTarget2.x > 0.5f)
            {
                for (float j = 0.1f; j < parabolaTarget2.x; j = j + 0.1f)
                {
                    Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                    Vector2 vector2 = new Vector2(savedStart.x + (j - 0.1f), savedStart.y + ((a * ((j - 0.1f) * (j - 0.1f))) + (b * (j - 0.1f))));

                    if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                    {
                        blocked = true;
                    }
                }
            }
            else if (parabolaTarget2.x < -0.5f)
            {
                for (float j = -0.1f; j > parabolaTarget2.x; j = j - 0.1f)
                {
                    Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                    Vector2 vector2 = new Vector2(savedStart.x + (j + 0.1f), savedStart.y + ((a * ((j + 0.1f) * (j + 0.1f))) + (b * (j + 0.1f))));

                    if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                    {
                        blocked = true;
                    }
                }
            }
            else if (parabolaTarget2.x is > 0.25f or < -0.25f)
            {
                if (parabolaTarget2.x > 0f)
                {
                    for (float j = 0.05f; j < parabolaTarget2.x; j = j + 0.05f)
                    {
                        Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                        Vector2 vector2 = new Vector2(savedStart.x + (j - 0.05f), savedStart.y + ((a * ((j - 0.05f) * (j - 0.05f))) + (b * (j - 0.05f))));

                        if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                        {
                            blocked = true;
                        }
                    }
                }
                else
                {
                    for (float j = -0.05f; j > parabolaTarget2.x; j = j - 0.05f)
                    {
                        Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                        Vector2 vector2 = new Vector2(savedStart.x + (j + 0.05f), savedStart.y + ((a * ((j + 0.05f) * (j + 0.05f))) + (b * (j + 0.05f))));

                        if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                        {
                            blocked = true;
                        }
                    }
                }
            }
            else
            {
                Vector2 vector = new Vector2(savedStart.x, savedStart.y);
                Vector2 vector2 = new Vector2(savedStart.x + parabolaTarget2.x, savedStart.y + parabolaTarget2.y);

                if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                {
                    blocked = true;
                }
            }

            if (blocked == false)
            {
                return parabolaOther3;
            }

            if (firstTime)
            {
                upMoved = 0.5f;
            }
            else
            {
                if (upMoved == 0.75f)
                {
                    upMoved = 1.25f;
                }
                else
                {
                    upMoved = upMoved + 0.25f;
                }
            }

            firstTime = false;
        }

        return new Vector2(0f, 0f);
    }

    public static Vector2 ReturnOtherDown(HumanoidScript throwerScript, Vector2 target, bool isWeaponObject = false)
    {
        float upMoved = -0.5f;
        bool firstTime = true;

        int cycles = 4;

        if (isWeaponObject)
        {
            cycles = 1;
        }

        for (int i = 0; i < cycles; i++)
        {
            Vector2 parabolaTarget2 = target;
            Vector2 parabolaStart = new Vector2(throwerScript.Position().x + 0.2f, throwerScript.Position().y - 0.2f);

            if (PlayerScript.Instance.IsFlipped)
            {
                parabolaStart = new Vector2(throwerScript.Position().x - 0.2f, throwerScript.Position().y - 0.2f);
            }

            float yOther3 = parabolaStart.y + upMoved;

            if (isWeaponObject)
            {
                yOther3 = (parabolaTarget2.y + parabolaStart.y) / 2f + 0.2f;
            }

            Vector2 savedStart = parabolaStart;
            Vector2 parabolaOther3 = new Vector2(((parabolaTarget2.x - parabolaStart.x) / 4f) + parabolaStart.x, yOther3);

            parabolaStart = new Vector2(0f, 0f);
            parabolaTarget2 = parabolaTarget2 - savedStart;
            parabolaOther3 = parabolaOther3 - savedStart;

            float a = (parabolaTarget2.y - ((parabolaOther3.y * parabolaTarget2.x) / parabolaOther3.x)) / ((parabolaTarget2.x * parabolaTarget2.x) - (parabolaOther3.x * parabolaTarget2.x));
            float b = (parabolaOther3.y / parabolaOther3.x) - (a * parabolaOther3.x);

            bool blocked = false;

            if (parabolaTarget2.x > 0.5f)
            {
                for (float j = 0.1f; j < parabolaTarget2.x; j = j + 0.1f)
                {
                    Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                    Vector2 vector2 = new Vector2(savedStart.x + (j - 0.1f), savedStart.y + ((a * ((j - 0.1f) * (j - 0.1f))) + (b * (j - 0.1f))));

                    if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                    {
                        blocked = true;
                    }
                }
            }
            else if (parabolaTarget2.x < -0.5f)
            {
                for (float j = -0.1f; j > parabolaTarget2.x; j = j - 0.1f)
                {
                    Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                    Vector2 vector2 = new Vector2(savedStart.x + (j + 0.1f), savedStart.y + ((a * ((j + 0.1f) * (j + 0.1f))) + (b * (j + 0.1f))));

                    if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                    {
                        blocked = true;
                    }
                }
            }
            else
            {
                if (parabolaTarget2.x > 0f)
                {
                    for (float j = 0.05f; j < parabolaTarget2.x; j = j + 0.05f)
                    {
                        Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                        Vector2 vector2 = new Vector2(savedStart.x + (j - 0.05f), savedStart.y + ((a * ((j - 0.05f) * (j - 0.05f))) + (b * (j - 0.05f))));

                        if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                        {
                            blocked = true;
                        }
                    }
                }
                else
                {
                    for (float j = -0.05f; j > parabolaTarget2.x; j = j - 0.05f)
                    {
                        Vector2 vector = new Vector2(savedStart.x + j, savedStart.y + ((a * j * j) + (b * j)));
                        Vector2 vector2 = new Vector2(savedStart.x + (j + 0.05f), savedStart.y + ((a * ((j + 0.05f) * (j + 0.05f))) + (b * (j + 0.05f))));

                        if (IsVisibilityBlocked(new Vector2(vector.x, vector.y), new Vector2(vector2.x, vector2.y)) || (a > 0f))
                        {
                            blocked = true;
                        }
                    }
                }
            }

            if (blocked == false)
            {
                return parabolaOther3;
            }

            if (firstTime)
            {
                upMoved = -1f;
            }
            else
            {
                if (upMoved == -0.75f)
                {
                    upMoved = -0.25f;
                }
                else
                {
                    upMoved = upMoved + 0.25f;
                }
            }

            firstTime = false;
        }

        return new Vector2(0f, 0f);
    }

    public static bool ShouldSeeThePoint(BotScript botScript, Vector2 targetPosition, bool onlyAbsoluteVisibility, bool flipBot, float visibilityX, float visibilityY)
    {
        float extra = 0f;

        if (botScript.State == State.Combat)
        {
            extra = 0.5f;
        }

        float multiplier = 1f;

        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            multiplier = 2f;
        }

        float maxVisibilityX;
        float minVisibilityX;
        float minVisibilityY;
        float maxVisibilityY;

        float maxAbsVisibilityX;
        float minAbsVisibilityX;
        float minAbsVisibilityY;
        float maxAbsVisibilityY;

        Vector2 botPosition = botScript.Transform.position;

        if (((botScript.IsFlipped == false) &&
            (flipBot == false)) || (botScript.IsFlipped && flipBot))
        {
            maxVisibilityX = botPosition.x + visibilityX + extra;
            minVisibilityX = botPosition.x - 1f;
            minVisibilityY = botPosition.y - (visibilityY * multiplier);
            maxVisibilityY = botPosition.y + (visibilityY * multiplier);

            maxAbsVisibilityX = botPosition.x + ((visibilityX + extra) * 0.2f);
            minAbsVisibilityX = botPosition.x - 0.5f;
            minAbsVisibilityY = botPosition.y - (visibilityY * multiplier * 0.5f);
            maxAbsVisibilityY = botPosition.y + (visibilityY * multiplier * 0.5f);
        }
        else
        {
            maxVisibilityX = botPosition.x + 1f;
            minVisibilityX = botPosition.x - visibilityX - extra;
            minVisibilityY = botPosition.y - (visibilityY * multiplier);
            maxVisibilityY = botPosition.y + (visibilityY * multiplier);

            maxAbsVisibilityX = botPosition.x + 0.5f;
            minAbsVisibilityX = botPosition.x - ((visibilityX - extra) * 0.2f);
            minAbsVisibilityY = botPosition.y - (visibilityY * multiplier * 0.5f);
            maxAbsVisibilityY = botPosition.y + (visibilityY * multiplier * 0.5f);
        }

        if (onlyAbsoluteVisibility == false)
        {
            return ((IsPositionInsideRectangleVision(targetPosition, maxVisibilityX, minVisibilityX, maxVisibilityY, minVisibilityY)) &&
                   ((IsPositionInsideCircleVision(botScript, targetPosition)) || (IsPositionInsideDoubleConeVision(botScript, targetPosition))));
        }
        else
        {
            return ((IsPositionInsideRectangleVision(targetPosition, maxAbsVisibilityX, minAbsVisibilityX, maxAbsVisibilityY, minAbsVisibilityY)) &&
                   ((IsPositionInsideCircleVision(botScript, targetPosition)) || (IsPositionInsideDoubleConeVision(botScript, targetPosition))));
        }
    }

    public static bool IsPositionInsideRectangleVision(Vector2 targetPosition, float maxX, float minX, float maxY, float minY)
    {
        return ((targetPosition.x < maxX) && (targetPosition.x > minX) && (targetPosition.y < maxY) &&
                (targetPosition.y > minY));
    }

    public static bool IsPositionInsideDoubleConeVision(BotScript botScript, Vector2 targetPosition, float coneAngle = 35f)
    {
        float movedX = 0f;

        if (botScript.IsFlipped == false)
        {
            movedX = -0.1f;
        }
        else
        {
            movedX = 0.1f;
        }

        Vector2 botPosition = botScript.Transform.position;
        Vector2 pointOfView = new Vector2(botPosition.x + movedX, botPosition.y);
        
        Vector2 direction = targetPosition - pointOfView;

        float angle = Vector2.Angle(direction, botScript.Transform.right);

        if (angle > 90f)
        {
            angle = 180f - angle;
        }

        if (angle > coneAngle)
        {
            return false;
        }

        return (((targetPosition.x > pointOfView.x) && (botScript.IsFlipped == false)) ||
                ((targetPosition.x < pointOfView.x) && botScript.IsFlipped));
    }

    public static bool IsPositionInsideCircleVision(HumanoidScript humanoidScript, Vector2 targetPosition)
    {
        Vector2 botPosition = humanoidScript.Transform.position;

        if (Vector2.Distance(targetPosition, botPosition) < 0.3f)
        {
            return true;
        }
        else if ((humanoidScript.AlreadyToStairs == false) &&
                (Mathf.Abs(targetPosition.x - botPosition.x) < 1f) && (Mathf.Abs(targetPosition.y - botPosition.y) < 0.3f))
        {
            return true;
        }

        return false;
    }

    public static bool IsHostileVisibilityBlocked(HumanoidScript humanoidScript, HumanoidScript hostileScript)
    {
        Vector2 humanoidPosition = humanoidScript.Transform.position;
        Vector2 hostilePosition = hostileScript.Transform.position;
        
        return (IsVisibilityBlocked((Vector2)humanoidPosition, (Vector2)hostilePosition + new Vector2(0f, -0.2f))) &&
               (IsVisibilityBlocked((Vector2)humanoidPosition, (Vector2)hostilePosition + new Vector2(0f, 0.1f)));
    }

    public static LayerMask GetVisibilityBlockLayerMask(bool includeSmokeAsMask = true)
    {
        int layerMask = LayerMask.GetMask("Walls", "Smoke", "Ground");

        if (includeSmokeAsMask == false)
        {
            layerMask = LayerMask.GetMask("Walls", "Ground");
        }

        return layerMask;
    }

    public static bool IsVisibilityBlocked(Vector2 position1, Vector2 position2, bool includeSmokeAsMask = true)
    {
        /*
        // Bit shift the index of the layer (8) to get a bit mask
        int layerMask = 1 << 8;

        // This would cast rays only against colliders in layer 8.
        // But instead we want to collide against everything except layer 8. The ~ operator does this, it inverts a bitmask.
        layerMask = ~layerMask;
        */

        int layerMask = LayerMask.GetMask("Walls", "Smoke", "Ground");

        if (includeSmokeAsMask == false)
        {
            layerMask = LayerMask.GetMask("Walls", "Ground");
        }

        RaycastHit2D hit = Physics2D.Raycast(position1,
                          position2 - position1,
                          Vector2.Distance(position1, position2), layerMask);

        if (hit.collider == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
