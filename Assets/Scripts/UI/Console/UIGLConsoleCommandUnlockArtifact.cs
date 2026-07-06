using System.Linq;
using System.Text;
using Kit.UI.Commands;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Console Commands/UnlockArtifact")]
public class UIGLConsoleCommandUnlockArtifact : UIConsoleCommand
{
    public override string GetName()
    {
        return "unlockartifact";
    }

    public override string GetQuickInfo()
    {
        return "unlockArtifact [artifact name] | --all";
    }

    public override string GetHelp()
    {
        StringBuilder stringBuilder = new StringBuilder();

        stringBuilder.AppendLine("A command to unlock an artifact. Possible ways to use are:");
        stringBuilder.AppendLine("unlockArtifact [artifact name]");
        stringBuilder.AppendLine("unlockArtifact --all");

        stringBuilder.AppendLine();
        stringBuilder.AppendLine("Available artifacts: ");

        for (int i = 0; i < ArtifactSystem.Instance.AllArtifacts.Count; i++)
        {
            stringBuilder.Append($"{ArtifactSystem.Instance.AllArtifacts[i].ArtifactName}\t");
        }

        return stringBuilder.ToString();
    }

    public override string Action(string[] parameters)
    {
        if (parameters.Contains("--all"))
        {
            for (int i = 0; i < ArtifactSystem.Instance.AllArtifacts.Count; i++)
            {
                if (!ArtifactSystem.Instance.AllArtifacts[i].IsUnlocked)
                {
                    ArtifactSystem.Instance.UnlockArtifact(ArtifactSystem.Instance.AllArtifacts[i]);
                }
            }

            return "Unlock artifact - all artifacts unlocked!";
        }

        if (parameters.Length != 1)
        {
            return "Unlock artifact - you must specify the artifact's name!";
        }

        string artifactName = parameters[0];

        for (int i = 0; i < ArtifactSystem.Instance.AllArtifacts.Count; i++)
        {
            if (string.Equals(ArtifactSystem.Instance.AllArtifacts[i].ArtifactName, artifactName, System.StringComparison.CurrentCultureIgnoreCase))
            {
                if (ArtifactSystem.Instance.AllArtifacts[i].IsUnlocked)
                {
                    return "Unlock artifact - artifact already unlocked!";
                }

                ArtifactSystem.Instance.UnlockArtifact(ArtifactSystem.Instance.AllArtifacts[i]);
                return "Unlock artifact - successful!";
            }
        }

        return "Unlock artifact - no artifact found with that name!";
    }
}
