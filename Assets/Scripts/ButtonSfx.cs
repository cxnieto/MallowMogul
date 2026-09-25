using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSfx : MonoBehaviour
{
    [SerializeField] private Sfx sfx = Sfx.Button;

    private void Awake() => GetComponent<Button>().onClick.AddListener(() => AudioManager.TryPlay(sfx));
}
