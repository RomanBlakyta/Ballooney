using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    private Character character;

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Start()
    {
        character.OnCharacterDrag += Character_OnCharacterDrag;
    }

    private void Character_OnCharacterDrag(object sender, Character.OnCharacterDragEventArgs e)
    {
        Vector3 scaleVector = e.character.transform.localScale;
        scaleVector.x = e.scale;
        scaleVector.y = e.scale;
        e.character.transform.localScale = scaleVector;
    }
}
