using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Adri888
{
    using static Adri888Core;
    public class UIManager : MonoBehaviour
    {
        [SerializeField] public Color _normalColor = Color.white;

        void Start()
        {
            UpdateSkillsUI();
        }

        public void ClearUI()
        {
            // En lugar de pintarlos todos normales, evaluamos si están bloqueados o no
            UpdateSkillsUI();
        }

        public void UpdateHealth(int currentHealth, int maxHealth)
        {
            //healthText.text = $"{currentHealth}/{maxHealth}";
            //for (int i = 0; i < skills.Length; i++) skills[i].SetColor(GetColor(i));
            UpdateSkillsUI();
        }
        public void UpdateSkillsUI()
        {
            
        }
        
        public void ResetSkillHighlight()
        {
            //gameManager.selectedSkill = -1;
            //if (FleshRipper.SelectedRipper != null) EvaluateSkills(FleshRipper.SelectedRipper.Health);
            //else ClearUI();
        }

        public void SelectButton(int pos)
        {
            // SOLUCIÓN AL BUG DEL CLICK: Verificamos si la habilidad está bloqueada.
            // Si está bloqueada (false) en el LevelSO actual, abortamos la función con "return" y no hace nada.
            //if (gameManager.phaseSO != null && !gameManager.phaseSO.unlockedSkills[pos]) return;

            //gameManager.selectedSkill = pos;
            UpdateSkillsUI(); // Actualizamos todos los colores para que se note la selección
            //skills[pos].PaintSelected();
        }
        /*public void NextButtonGO()
        {
            currentButtonGO = currentButtonGO.FindSelectableOnDown();
            currentButtonGO.Select();
        }*/
    }
}