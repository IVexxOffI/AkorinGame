using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AbilityButton : MonoBehaviour
{
    public string abilityName;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => {
            var manager = FindObjectOfType<AttackManager>();
            if (manager != null && manager.enabled)
            {
                manager.AttemptAttack(abilityName);
            }
        });
    }
}