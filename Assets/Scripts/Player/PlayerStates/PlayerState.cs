namespace WaWaWW
{
    public abstract class PlayerState
    {
        protected PlayerController PlayerController;
        public PlayerState(PlayerController controller)
        {
            PlayerController = controller;
        }

        protected void ChangeState(PlayerState newState)
        {
            Exit();
            newState.Start();
            PlayerController.CurrentState = newState;
        }
        public abstract void Start();
        public abstract void Update();
        public abstract void Exit();
    }
}
