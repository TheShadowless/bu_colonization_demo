using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Six neighbouring fields in HexDirection order. Only SelectYield commits a change.</summary>
public sealed class FieldPlanner : MonoBehaviour
{
    [System.Serializable]
    private struct Field
    {
        public Button button;
        public Image artwork;
        public TMP_Text direction;
        public TMP_Text terrain;
    }

    [SerializeField] private Field[] choices;
    [SerializeField] private TMP_Text impact;
    [SerializeField] private TMP_Text guidance;
    private static readonly string[] Compass = { "ซ้ายบน", "ขวาบน", "ขวา", "ขวาล่าง", "ซ้ายล่าง", "ซ้าย" };
    private TerrainSlot[] slots;
    private TerrainSlot selected;
    private UnitDrag drag;
    private int focused = -1;

    private void Awake()
    {
        for (int i = 0; i < choices.Length; i++)
        {
            int index = i;
            choices[i].button.onClick.AddListener(() => UIManager.instance.PreviewTerrain(slots[index]));
        }
    }

    public void Present(TerrainSlot[] around, TerrainSlot current, UnitDrag pending)
    {
        slots = around;
        selected = current;
        drag = pending;
        for (int i = 0; i < choices.Length; i++)
        {
            var field = choices[i];
            var slot = slots[i];
            var hex = slot.Hex;
            bool allowed = slot.CanAssign(drag);
            bool here = current == slot;
            string state = !hex ? "นอกแผนที่" : !allowed ? "มีคนทำงาน" : here ? "กำลังดู" :
                hex.Labor == pending.LandUnit ? "งานเดิม" : "";
            field.button.interactable = allowed;
            field.button.image.color = here ? new Color32(42, 103, 94, 255) : new Color32(17, 37, 50, 255);
            field.direction.text = Compass[i] + (state.Length > 0 ? " • " + state : "");
            field.direction.color = here ? new Color32(255, 217, 147, 255) : new Color32(197, 213, 213, 255);
            field.terrain.text = hex ? (hex.HasForest ? "ป่า • " : "") + hex.HexName : "—";
            field.artwork.enabled = hex;
            if (hex)
            {
                var sprite = hex.HasForest && hex.ForestSprite.sprite ? hex.ForestSprite.sprite : hex.TerrainSprite.sprite;
                field.artwork.sprite = sprite;
                field.artwork.material = HexArtworkProfiles.GetUIMaterial(sprite);
                field.artwork.color = new Color(1, 1, 1, allowed ? 1f : .45f);
            }
        }
        ResetPreview();
    }

    public void Inspect(int id)
    {
        if (!selected || !drag || !selected.CanAssign(drag) || id < 0 || id >= YieldRules.RawProductCount) return;
        focused = id;
        var game = GameManager.instance;
        var worker = drag.LandUnit;
        var town = game.CurTown;
        var here = YieldRules.FieldYield(selected.Hex, id, worker);
        int best = 0, index = -1;
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].CanAssign(drag)) continue;
            int value = YieldRules.FieldYield(slots[i].Hex, id, worker);
            if (value > best) { best = value; index = i; }
        }
        string product = game.ProductData[id].productName;
        guidance.text = best > here ? $"ลองเทียบช่อง{Compass[index]} • คนเดิมผลิต{product}ได้ {best} หน่วยต่อเทิร์น"
            : best == 0 ? $"ยังไม่มีช่องว่างที่คนนี้ผลิต{product}ได้" : $"ช่องนี้ให้{product}สูงสุดในพื้นที่ที่เลือกได้ • {best} หน่วยต่อเทิร์น";
        if (here == 0)
        {
            impact.text = "พื้นที่นี้ผลิตไม่ได้ ลองเลือกช่องอื่นด้านบน";
            return;
        }

        var after = town.PreviewField(worker, selected.Hex, id);
        var delta = new StringBuilder();
        for (int i = 0; i < after.Length; i++)
        {
            int change = after[i] - town.TotalYieldThisTurn[i];
            if (change == 0) continue;
            delta.Append(change > 0 ? "   <color=#A1DBB8>" : "   <color=#FFBAA2>");
            delta.Append(game.ProductData[i].productName).Append(' ').Append(change.ToString("+0;-0")).Append("</color>");
        }
        impact.text = delta.Length == 0 ? "ผลผลิตสุทธิทั้งเมืองเท่าเดิม" : "ผลต่างทั้งเมืองต่อเทิร์น" + delta;
    }

    public void Leave(int id)
    {
        if (focused == id) ResetPreview();
    }

    private void ResetPreview()
    {
        focused = -1;
        impact.text = "เลือกช่องด้านบนเพื่อเปรียบเทียบ • ชี้ที่งานเพื่อดูผลต่างทั้งเมือง";
        guidance.text = "คลิกงานเพื่อยืนยัน หรือยกเลิกเพื่อคงงานเดิม";
    }
}
