using System.Text;
using Kit.Camera;
using UnityEngine;

[System.Serializable]
public class TeleportPoint
{
    [SerializeField]
    private string _teleportPointName;
    public string TeleportPointName => _teleportPointName;

    [SerializeField]
    private Vector2 _point;
    public Vector2 Point => _point;
}

namespace Kit.UI.Commands
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Console Commands/Teleport")]
    public class UIConsoleCommandTeleport : UIConsoleCommand
    {
        public override string GetName()
        {
            return "teleport";
        }

        public override string GetQuickInfo()
        {
            return "teleport [teleport point name] | [x] [y]";
        }

        public override string GetHelp()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("A command to teleport your player to a specific location in the scene. Possible ways to use are: ");
            stringBuilder.AppendLine("teleport [teleport point name]");
            stringBuilder.AppendLine("teleport [x] [y]");

            stringBuilder.AppendLine("Available positions: ");

            if (ConsoleTeleportDataScript.Instance == null)
            {
                stringBuilder.AppendLine("No ConsoleTeleportDataScript found. Add it to the scene!");
                return stringBuilder.ToString();
            }

            foreach (TeleportPoint teleportPoint in ConsoleTeleportDataScript.Instance.TeleportPoints)
            {
                stringBuilder.Append($"{teleportPoint.TeleportPointName}\t");
            }

            return stringBuilder.ToString();
        }

        protected virtual void TeleportPlayer(Vector2 position)
        {
            Transform playerTransform = PlayerConsolableScript.Instance.transform;

            playerTransform.position = new Vector3(position.x, position.y,
                playerTransform.position.z);

            CameraScript.Main.ForceSetCameraPosition(new Vector2(position.x, position.y + 1f));
        }

        public override string Action(string[] parameters)
        {
            if (PlayerConsolableScript.Instance == null)
            {
                return "Teleport - player not found! Please, add PlayerConsolableScript to player";
            }

            if (ConsoleTeleportDataScript.Instance == null)
            {
                return "No ConsoleTeleportDataScript found. Add it to the scene!";
            }

            if (parameters.Length == 1)
            {
                TeleportPoint teleportPoint = ConsoleTeleportDataScript.Instance.TeleportPoints.Find(
                    x => x.TeleportPointName == parameters[0]);

                if (teleportPoint == null)
                {
                    return "Teleport - failed - teleport point not found! Please, check the name of the teleport point or add it to the list of teleport points";
                }

                TeleportPlayer(teleportPoint.Point);
                return "Teleport - success!";
            }

            if (parameters.Length == 2)
            {
                float x = float.Parse(parameters[0]);
                float y = float.Parse(parameters[1]);

                TeleportPlayer(new Vector2(x, y));
                return "Teleport - success!";
            }

            return "Teleport - failed - wrong number of parameters!";
        }
    }
}