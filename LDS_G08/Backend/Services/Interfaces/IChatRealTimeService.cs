namespace Backend.Services.Interfaces
{
    /// <summary>
    /// Interface for real time chat service operations
    /// </summary>
    public interface IChatRealTimeService
    {
        /// <summary>
        /// Subscribe two users on a specific channel
        /// </summary>
        /// <param name="userA">The ID of the first user</param>
        /// <param name="userB">The ID of the second user</param>
        /// <param name="onMessage">Message sent to the channel</param>
        void SubscribeToChat(int userA, int userB, Action<ChatMessageDto> onMessage);
    }
}