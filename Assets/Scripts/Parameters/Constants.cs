namespace Assets.Scripts.Parameters
{
    public static class Constants
    {
        public static class LayerNames
        {
            public const string PlayerLayer = "Player";
            public const string GroundLayer = "Ground";
            public const string SceneryLayer = "Scenery";
            public const string WallLayer = "Wall";
            public const string PickupLayer = "Pickup";
            public const string UILayer = "UI";
            public const string EnemyLayer = "Enemies";
        }
        public static class TagNames
        {
            public const string BorderTag = "Border";
            public const string SpriteTag = "Sprite";
        }
        public static class StateNames
        {
            public const string IdleState = "Idle";
            public const string WalkState = "Walk";
            public const string RunState = "Run";
            public const string JumpState = "Jump";
            public const string CrouchState = "Crouch";
            public const string AttackState = "Attack";
            public const string GetHitState = "Attack";
        }
        public static class AnimatorParametersNames
        {
            public const string MoveXParameter = "MoveX";
            public const string MoveZParameter = "MoveZ";
            public const string IsRunningParameter = "IsRunning";
            public const string IsWalkingParameter = "IsWalking";
            public const string IsJumpingParameter = "IsJumping";
            public const string IsCrouchingParameter = "IsCrouching";

            public const string PunchParameter = "Punch";
            public const string GetHitParameter = "GetHit";
            public const string DieParameter = "Die";
        }
        public static class Numbers
        {
            public const int MaxRecipeLength = 3;
        }
    }
}
