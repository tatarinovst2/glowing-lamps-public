using System;
using System.Text;
using Kit.Camera;
using UnityEngine;

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Move")]
    public class UIConsoleCommandMove : UIConsoleCommand
    {
        public override string GetName()
        {
            return "move";
        }

        public override string GetQuickInfo()
        {
            return "move [direction] | [x] [y]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to move your player in a direction or by units. Possible ways to use are: ");
            stringBuilder.AppendLine("move [direction]");
            stringBuilder.AppendLine("move [x] [y]");

            stringBuilder.AppendLine("Available directions: up, left, down, right");

            return stringBuilder.ToString();
        }

        public override string Action(string[] parameters)
        {
            if (PlayerConsolableScript.Instance == null)
            {
                return "Teleport - player not found! Please, add PlayerConsolableScript to player";
            }

            Transform playerTransform = PlayerConsolableScript.Instance.transform;

            if (parameters.Length == 1)
            {
                string direction = parameters[0];
                    
                float moveDistance = 5f;
                    
                if (direction == "up")
                {
                    playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y + moveDistance,
                        playerTransform.position.z);
                        
                    if (CameraScript.Main != null)
                    {
                        CameraScript.Main.transform.position = new Vector3(CameraScript.Main.transform.position.x,
                            CameraScript.Main.transform.position.y + moveDistance,
                            CameraScript.Main.transform.position.z);
                    }

                    return "Move - success!";
                }

                if (direction == "down")
                {
                    playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y - moveDistance,
                        playerTransform.position.z);
                        
                    if (CameraScript.Main != null)
                    {
                        CameraScript.Main.transform.position = new Vector3(CameraScript.Main.transform.position.x,
                            CameraScript.Main.transform.position.y - moveDistance,
                            CameraScript.Main.transform.position.z);
                    }
                        
                    return "Move - success!";
                }

                if (direction == "left")
                {
                    playerTransform.position = new Vector3(playerTransform.position.x - moveDistance, playerTransform.position.y,
                        playerTransform.position.z);
                        
                    if (CameraScript.Main != null)
                    {
                        CameraScript.Main.transform.position = new Vector3(CameraScript.Main.transform.position.x - moveDistance,
                            CameraScript.Main.transform.position.y,
                            CameraScript.Main.transform.position.z);
                    }
                        
                    return "Move - success!";
                }

                if (direction == "right")
                {
                    playerTransform.position = new Vector3(playerTransform.position.x + moveDistance, playerTransform.position.y,
                        playerTransform.position.z);
                        
                    if (CameraScript.Main != null)
                    {
                        CameraScript.Main.transform.position = new Vector3(CameraScript.Main.transform.position.x + moveDistance,
                            CameraScript.Main.transform.position.y,
                            CameraScript.Main.transform.position.z);
                    }
                        
                    return "Move - success!";
                }

                return "Move - failed - wrong direction!";
            }

            if (parameters.Length == 2)
            {
                float xMovement;
                float yMovement;

                try
                {
                    xMovement = float.Parse(parameters[0]);
                    yMovement = float.Parse(parameters[1]);
                }
                catch (Exception e)
                {
                    return $"Move - failed - wrong parameters! {e.Message}";
                }

                playerTransform.position = new Vector3(playerTransform.position.x + xMovement,
                    playerTransform.position.y + yMovement,
                    playerTransform.position.z);

                if (CameraScript.Main != null)
                {
                    CameraScript.Main.transform.position = new Vector3(
                        CameraScript.Main.transform.position.x + xMovement,
                        CameraScript.Main.transform.position.y + yMovement,
                        CameraScript.Main.transform.position.z);
                }

                return "Move - success!";
            }

            return "Move - error - wrong number of parameters!";
        }
    }
}