using System.Collections.Generic;

namespace Backgammon.AI
{
    public class GameWeights
    {
        public float Fill { get; set; } = 0.6f;
        public float Pair { get; set; } = 0.2f;
        public float PairEnd { get; set; } = 0.05f;
        public float ChainDist { get; set; } = 0.2f;
        public float Holes { get; set; } = -0.015f;
        public float Pass { get; set; } = 0.2f;
        public float OnEnemyBase { get; set; } = 0.5f;
        public float OnEnemyBaseE { get; set; } = 0.2f;
        public float MovInHome { get; set; } = -1.0f;
        public float DangerStart { get; set; } = 0.04f;
        public float DangerEnd { get; set; } = 0.15f;
        public float DangerAdd { get; set; } = 0.4f;
        public float CanPlace { get; set; } = 2f;
        public float OpCanPlace { get; set; } = -3f;
        public float NearHome { get; set; } = 0.0015f;
        public float HeadMul { get; set; } = 0.015f;
        public float Head { get; set; } = 1f;
        public float Tower { get; set; } = -0.2f;
        public float Length { get; set; } = -0.1f;
        public float LengthEnd { get; set; } = -0.25f;
        public float Throw { get; set; } = 1000f;
        public float Home { get; set; } = 0.2f;
        public float HomeMiddle { get; set; } = 0.3f;
        public float HomeEnd { get; set; } = 0.3f;
        public float Rand { get; set; } = 0.0f;

        public List<float> FieldStart { get; set; } = new List<float>
        {
            0f, 1.0f, 1.05f, 1.1f, 1.15f, 1.2f, 1.25f, 0f, 0f, 0.1f, 0.2f, 0.0f, 0.4f, 1.0f, 1.6f, 1.7f, 2f, 2f, 2f, 0f,
            0f, 0f, 0f, 0f
        };

        public List<float> FieldMiddle { get; set; } = new List<float>
        {
            -0.2f, -0.2f, -0.1f, -0.1f, -0.1f, -0.1f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0f, 0f, 0f, 0f, 0f, 0f, 0f,
            0f, 0f, 0f, 0f, 0f
        };
    }
}