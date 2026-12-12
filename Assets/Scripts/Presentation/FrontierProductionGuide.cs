using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FrontierProductionGuide : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image page;
    [SerializeField] private TMP_Text pageNumber;
    [SerializeField] private Sprite[] diagrams;
    [SerializeField] private TMP_Text thaiTitle;
    [SerializeField] private TMP_Text thaiBody;

    [SerializeField] private Image sourceArt;
    [SerializeField] private Image resultArt;
    [SerializeField] private TMP_Text sourceCaption;
    [SerializeField] private TMP_Text resultCaption;
    [SerializeField] private TMP_Text section;
    [SerializeField] private RectTransform progress;
    [SerializeField] private FrontierArt art;

    // Two product IDs per page. Negative entries reference non-product illustrations.
    private const int Ship = -1, Workshop = -2;
    private static readonly (int from, int to, string left, string right)[] Steps = {
        (0, Ship, "ผลผลิตในคลัง", "บรรทุกไปขาย"),
        (0, 5, "อาหารจากไร่นา", "ไม้จากป่า"),
        (1, 9, "น้ำตาล  1", "เหล้ารัม  1"),
        (2, 10, "ยาสูบ  1", "ซิการ์  1"),
        (3, 11, "ฝ้าย  1", "ผ้า  1"),
        (4, 12, "ขนสัตว์  1", "เสื้อขนสัตว์  1"),
        (6, 14, "แร่เหล็ก  2", "เครื่องมือ  1"),
        (14, 15, "เครื่องมือ  2", "ปืนคาบศิลา  1"),
        (5, Workshop, "ไม้  1", "งานก่อสร้าง  1"),
        (6, 14, "ตรวจวัตถุดิบ", "ตรวจผลผลิต"),
        (Ship, 13, "ขนส่งสินค้า", "ขายที่ยุโรป")
    };
    [SerializeField] private TMP_Text connector;

    private Sprite Illustration(int id)
    {
        if (id == Ship) return art.caravel;
        if (id == Workshop) return art.buildings[2];
        return GameManager.instance.ProductData[id].IconFor(null);
    }

    private static readonly string[] Titles = {
        "คู่มือการผลิตและการค้า",
        "อ่านผลผลิตของพื้นที่",
        "น้ำตาลและเหล้ารัม",
        "ยาสูบและซิการ์",
        "ฝ้ายและผ้า",
        "ขนสัตว์และเสื้อขนสัตว์",
        "แร่เหล็กและเครื่องมือ",
        "เครื่องมือและปืนคาบศิลา",
        "ไม้และงานก่อสร้าง",
        "วางแผนการผลิตหนึ่งเทิร์น",
        "ทดลอง เปรียบเทียบ และปรับแผน"
    };

    private static readonly string[] Bodies = {
        "เลือกพื้นที่ → ส่งคนงาน → ดูผลคาดการณ์ → จบเทิร์น → ตรวจคลังสินค้า\n\nทรัพยากรจากอาณานิคมใช้เป็นเสบียง วัตถุดิบ หรือบรรทุกเรือไปขายที่ยุโรปได้\n\nใช้ปุ่มหน้าก่อนและหน้าถัดไปเพื่ออ่านแต่ละหัวข้อ",
        "ลากคนงานจากแถวคนงานว่างไปยังช่องรอบเมือง แล้วเลือกทรัพยากร\n\nแต่ละพื้นที่ให้ผลผลิตต่างกัน ผู้เชี่ยวชาญที่ตรงกับงานจะเพิ่มผลผลิตพื้นฐานเป็นสองเท่า\n\nเมนูจะแสดงจำนวนที่จะได้ก่อนยืนยัน กดยกเลิกเพื่อกลับไปทำงานเดิม",
        "ชาวไร่อ้อยหาวัตถุดิบ ส่วนการกลั่นเป็นขั้นตอนแปรรูป\n\nหากจะส่งออกน้ำตาล ให้เลือกเรือแล้วลากน้ำตาลจากคลังลงช่องบรรทุก",
        "เลือกพื้นที่ที่เหมาะกับการปลูกยาสูบและจัดคนงานให้ตรงอาชีพ\n\nเปรียบเทียบราคาขายสินค้าแต่ละชนิดที่ตลาดยุโรปก่อนวางแผนขนส่ง",
        "ชาวไร่ฝ้ายและช่างทอผ้าทำงานคนละขั้นในห่วงโซ่การผลิต\n\nวางแผนว่าจะขายวัตถุดิบหรือจัดเก็บไว้สำหรับการแปรรูป",
        "พรานดักสัตว์หาขนสัตว์จากพื้นที่ป่า\n\nถางป่าแล้วทรัพยากรขนสัตว์และไม้ของพื้นที่นั้นจะเปลี่ยนไป ควรตรวจผลคาดการณ์ก่อนตัดสินใจ",
        "ลากคนงานไปยังโรงตีเหล็กในหน้าเมือง แล้วดูป้ายวัตถุดิบที่ใช้และผลผลิต\n\nคนงานทั่วไปผลิตได้สูงสุด 1 ชุด ผู้เชี่ยวชาญผลิตได้สูงสุด 2 ชุดต่อเทิร์น เมื่อมีวัตถุดิบเพียงพอ",
        "ลากคนงานเข้าโรงทำปืนและเก็บเครื่องมือไว้ในคลังก่อนจบเทิร์น\n\nเครื่องมือที่เพิ่งผลิตในเทิร์นเดียวกันจะพร้อมใช้ในรอบถัดไป ตัวเลขติดลบในคลังคือจำนวนวัตถุดิบที่จะใช้",
        "คนตัดไม้หาไม้จากพื้นที่ป่า ส่วนช่างไม้ทำงานก่อสร้าง\n\nเก็บไม้ไว้ในคลังหรือบรรทุกไปขายตามแผนการพัฒนาอาณานิคม",
        "ตรวจวัตถุดิบและคนงาน แล้วจัดคนลงพื้นที่หรือโรงงาน\n\nอ่านผลคาดการณ์และป้ายขาดวัตถุดิบก่อนกดจบเทิร์น\n\nเปิดเมืองอีกครั้ง แล้วกดดูผลเทิร์นก่อนเพื่อตรวจยอดจริง",
        "ลองย้ายคนงานคนเดิมไปยังพื้นที่ต่างชนิด แล้วเปรียบเทียบผลผลิตก่อนยืนยัน\n\nดูผลเทิร์นก่อนเพื่อทบทวนสิ่งที่เกิดขึ้นจริง จากนั้นปรับตำแหน่งคนงานหรือแผนขนส่งในเทิร์นถัดไป\n\nการขายสินค้าทำที่ยุโรป ลากของจากเรือไปยังช่องสินค้าเดียวกันในตลาด"
    };

    private int PageCount => thaiTitle != null ? Titles.Length : diagrams.Length;
    private int index;
    public static FrontierProductionGuide Instance { get; private set; }
    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public bool IsOpen => panel != null && panel.activeSelf;
    public void Open() { index = 0; panel.SetActive(true); Refresh(); }
    public void Close() => panel.SetActive(false);
    public void Next() { index = (index + 1) % PageCount; Refresh(); }
    public void Previous() { index = (index + PageCount - 1) % PageCount; Refresh(); }
    private void Refresh()
    {
        if (thaiTitle != null && thaiBody != null)
        {
            page.enabled = false;
            thaiTitle.text = Titles[index];
            var step = Steps[index];
            sourceArt.sprite = Illustration(step.from);
            resultArt.sprite = Illustration(step.to);
            sourceCaption.text = step.left;
            resultCaption.text = step.right;
            connector.text = index == 1 ? "/" : "→";
            section.text = index switch {
                0 or 1 => "เริ่มต้นบริหารเมือง",
                6 => "โรงตีเหล็ก",
                7 => "โรงทำปืน",
                >= 2 and <= 8 => "แผนผังวัตถุดิบ",
                _ => "กลยุทธ์การค้า"
            };
            progress.anchorMax = new Vector2((index + 1f) / PageCount, 1f);
            thaiBody.text = Bodies[index];
        }
        else page.sprite = diagrams[index];
        pageNumber.text = (index + 1) + " / " + PageCount;
    }
}
