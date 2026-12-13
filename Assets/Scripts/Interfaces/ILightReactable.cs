// Anything that reacts to the player's light. The calls come from LightDetector.
public interface ILightReactable
{
    void OnLightEnter();
    void OnLightStay(float deltaTime);
    void OnLightExit();
}
