# แก้เกมให้ตรงคู่มืออาจารย์

วันที่ 28 พฤศจิกายน 2026 แก้ครบสามประเด็นจาก [ผลตรวจ 26 พฤศจิกายน](../audits/2026-11-26-gameplay-vs-manual.md) และสร้าง Windows Player ใหม่สำเร็จ

| ประเด็น | สิ่งที่แก้ | ผลตรวจสด |
|---|---|---|
| DOC 13 Purchase/Train | รวมชุดแก้ Week 13 ที่ผูกชื่อ ภาพ และราคากับ ID ของ callback จริง พร้อมเครื่องมือ Editor สำหรับ sync | ซื้อเรือ 5 รายการและฝึกคน 7 รายการผ่าน Input System; ชนิด รูป และเงินที่หักตรงทั้งหมด; เงินไม่พอผ่านทั้งสองเมนู |
| DOC 14 สถานะงาน | เรียก `ChangeStatusIcon()` หลังถางป่าและสร้างเมืองเสร็จ | รูปแสดงระหว่างทำงานและซ่อนพร้อมล้าง sprite เมื่อจบ ทดสอบผ่านปุ่ม End Turn สองวงจรผู้เล่น/AI |
| DOC 14 ภาพเริ่มเกม | เพิ่ม Preparation พร้อมภาพใหม่ระหว่าง RoyalCommission และ Departure | กด New Game → France → พระราชโองการ → เตรียมออกเรือ → ออกเดินทาง → Map01 ผ่าน virtual mouse ทุกปุ่ม และเกมกลับสู่ timeScale 1 |

หน้าเตรียมออกเรือใช้ภาพลูกเรือบรรทุกเสบียงลง Caravel ต่อจากภาพท่าเรือเดิม ข้อความและปุ่มเป็น uGUI/TMP ที่แก้ไขได้ ตรวจ Game view บน canvas 1920×1080 และภาพส่งออก 1920×1080/1280×720 แล้ว ไม่มีข้อความล้นหรือปุ่มถูกบัง เพิ่ม story ID 6 ต่อท้าย จึงรักษา ID และภาพหกเหตุการณ์เดิม

![หน้าเตรียมออกเรือ](2026-11-28/screenshots/preparation-2.png)

ไม่มีการเปลี่ยนราคา ชนิดตัวเลือกซื้อ/ฝึก ค่าทรัพยากร Week 1–2 หรือเพิ่มระบบโรงงาน/อัปเกรดอาคารในงานแก้นี้ Canva และ Teams ไม่ถูกเปลี่ยน

## ไฟล์และการตรวจสอบ

- โค้ด: `Assets/Scripts/GameManager.cs`, `Assets/Scripts/Scenes/SelectNation.cs`, `Assets/Scripts/Presentation/FrontierOverlay.cs`, `FrontierArt.cs`
- ข้อมูล/ภาพ: `Assets/Presentation/FrontierArt.asset`, `Assets/Textures/StudentDraft/Story/prepare-to-leave.png`
- ชุดแก้ Europe ที่รวมด้วย: `Assets/Scenes/Map01.unity`, `Assets/Editor/FrontierEuropeOfferSync.cs`, `Assets/Presentation/FrontierTitleOutline.mat`
- ผลทดสอบ: [validation.json](2026-11-28/validation.json), [เรือ](2026-11-28/ship-checks.json), [คน](2026-11-28/training-checks.json), [สถานะงาน](2026-11-28/status-completion.json), [ลำดับเริ่มเกม](2026-11-28/intro-checks.json)
- ภาพหน้าจอ: [Purchase](2026-11-28/screenshots/purchase.png), [Train](2026-11-28/screenshots/train.png), [Departure](2026-11-28/screenshots/departure.png)
- ภาพใหม่และที่มา: [generation-prompts.json](2026-11-28/generation-prompts.json); ไฟล์ต้นฉบับ 1672×941, พื้นหลังทึบ ใช้บน canvas เกม 1920×1080

ทดสอบใน Unity 6000.3.19f1 ด้วย uGUI/TMP และ InputSystemUIInputModule เงิน 40,000 และยูนิตที่ใช้ทดสอบเป็น fixture ชั่วคราว ไม่ได้บันทึกลงเกม ช่วงทดสอบกดปุ่มตั้ง IgnoreFocus เฉพาะตัวช่วยแล้วคืนค่าใน `finally` คืน Editor เป็น MainMenu ใน Edit Mode, scene ไม่ dirty, Run In Background=false และ Input System กลับ ResetAndDisableNonBackgroundDevices

ผล compile ผ่าน ไม่พบ gameplay error ใหม่ มีรายการ Console จากเครื่องมือเรียก `editor status` ซึ่ง Pipeline เก่าไม่รองรับและใช้ `editor_status` ได้ ส่วนการทดสอบ End Turn ครั้งแรกหยุดรอหน้าก่อตั้งอาณานิคมตามปกติ ตัวช่วยถูกปรับให้กด Continue จึงจบวงจรและยืนยันผลอีกครั้งได้ ไม่มีการแก้โค้ดเกมเพื่อข้ามเหตุการณ์ดังกล่าว

เอกสาร Unity ที่ใช้: uGUI `UIBasicLayout`, `class-RectTransform`, `EventSystem`, `script-GraphicRaycaster`, `script-CanvasScaler`; Input System `Settings` เรื่อง Background Behavior; Pipeline `scripts`, `editor-lifecycle-and-observability`, `build-and-compilation`

## ตัวเล่นและการเผยแพร่

Windows build: `Builds/FrontierAndCrown-20261128/FrontierAndCrown.exe` ผล **Succeeded, 0 errors, 1 warning** คำเตือนระบุว่า Pipeline สำหรับเครื่องมือไม่ได้เปิดใน Player เกมปกติยัง build ได้ ต้องเก็บโฟลเดอร์ Data และ runtime ข้าง exe ด้วย [ผล build](2026-11-28/build-report.json)

การทดสอบ input ในรายงานทำใน Editor ยังไม่อ้างว่าเล่นตัว build แบบครบเกมด้วยคน รายละเอียด commit และการ push ที่ตรวจยืนยันแล้วอยู่ใน [delivery-status.json](2026-11-28/delivery-status.json)
