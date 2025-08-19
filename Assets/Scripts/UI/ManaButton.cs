using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace TcgEngine.UI
{
    public class ManaButton : MonoBehaviour
    {
        public string group;
        public string value;

        public Image active_img;
        public Text amount_txt;
        public int amount = 0;

        public UnityAction<ManaButton> onClick;

        private bool active = false;
        private Button button;
        private static List<ManaButton> toggle_list = new List<ManaButton>();

        void Awake()
        {
            toggle_list.Add(this);
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            toggle_list.Remove(this);
        }

        void Start()
        {

        }

        private void Update()
        {
        }

        void OnClick()
        {
            amount = (amount + 1) % (GameplayData.Get().mana_deck + 1);
            amount_txt.text = amount.ToString();

            if (amount > 0)
                Activate();
            else 
                Deactivate();

            if (onClick != null)
                onClick.Invoke(this);
        }

        public void SetActive(bool act)
        {
            if (act) Activate();
            else Deactivate();
        }

        public void Activate()
        {
            active = true;
            if (active_img != null)
                active_img.enabled = true;
        }

        public void Deactivate()
        {
            active = false;
            amount_txt.text = "";
            if (active_img != null)
                active_img.enabled = false;
        }

        public bool IsActive()
        {
            return active;
        }

        public static int GetTotal(string group)
        {
            int count = 0;
            foreach (ManaButton toggle in toggle_list)
            {
                if (toggle.group == group)
                    count += toggle.amount;
            }

            return count;
        }
    }
}