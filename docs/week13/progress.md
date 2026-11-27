# Week 13 — Europe Purchase and Training

ตรวจตาม DOC Week 13 เมื่อ 21 พฤศจิกายน 2026 โดยแยกจาก Assignment 13 ใน Teams ซึ่งเป็นรายงาน Playtest ส่วนตัว

## Unity ที่เสร็จแล้ว

- ระบบ Purchase และ Train มีอยู่จากไฟล์อาจารย์ จึงคงวิธีซื้อ ชนิดยูนิต และราคาเดิม
- แก้ข้อมูลบนปุ่ม 10 จาก 12 รายการที่แสดงชื่อ รูป หรือราคาไม่ตรงกับ callback จริง โดยอ่าน ID ของ callback เพื่อเลือกข้อมูลจาก GameManager แทนการเดา ID ตามลำดับปุ่ม
- จัดหน้า Purchase และ Train ใหม่ด้วยภาพท่าเรือและตัวละครชุดที่อนุมัติไว้ แก้แถวล่างหลุดจอและข้อความ Market วาดทับหน้าต่าง
- เพิ่มเครื่องมือ Editor `Tools > Frontier & Crown > Sync Europe Offer Labels` สำหรับปรับชื่อ รูป และราคาจาก callback ที่มีอยู่ เมื่อเปลี่ยนข้อมูลในอนาคต

รายการซื้อเรือเดิม: Caravel 1,000; Merchantman 2,000; Galleon 3,000; Privateer 2,000; Frigate 5,000 Gold ข้อมูล Man of War ราคา 12,000 Gold ยังคงอยู่ แต่ไม่ได้เพิ่มเป็นปุ่มที่หก

รายการฝึกเดิม: Fisherman 800; Farmer 900; Ore Miner 1,000; Lumberjack 1,100; Hardy Pioneers 1,400; Carpenter 1,600; Soldier 1,800 Gold ไม่มีการตั้งราคาใหม่ในงานรอบนี้

## การตรวจสอบ

คลิกจริงผ่าน virtual Mouse, InputSystemUIInputModule และ GraphicRaycaster ใน Play Mode ที่มีเฟรมเดิน ทดสอบเรือทั้ง 5 และคนทั้ง 7 รายการ โดยตรวจชนิดยูนิต รูป การหักเงิน และการซ่อนยูนิตที่รอในยุโรป ทดสอบเงินไม่พอทั้งสองเมนูผ่าน เงิน 40,000 Gold ใช้เฉพาะ fixture และไม่บันทึกลงเกม

Map01 ไม่มี missing scripts, compilation ผ่าน และไม่มี Console error ใหม่ตั้งแต่ cursor เริ่มงาน 55/session `c53c2b2703b740f588680f4794466a53` คืน Editor เป็น MainMenu ใน Edit Mode และ Run In Background=false แล้ว ลบโฟลเดอร์ภาพ QA ชั่วคราวจาก Assets แล้ว

Windows Build: `Builds/FrontierAndCrown-Week13/FrontierAndCrown.exe` ผล Succeeded, 0 errors, 1 warning ว่า Pipeline สำหรับควบคุมเครื่องมือไม่ได้เปิดใน Player ต้องเก็บไฟล์ Data และ runtime ข้างตัว exe ไว้ด้วย การทดสอบ input ทำใน Editor; ไม่อ้างว่าทดสอบเล่นตัว build ครบวงจร

หลักฐาน: [validation.json](validation.json), [build report](build-report.json), [Purchase](screenshots/purchase.png), [Train](screenshots/train.png)

## Canva และงานที่รอ

เตรียมสไลด์ 5 หน้า: หน้าคั่น Week 13 / DOC Week 13, ภาพ Purchase, ภาพ Train, ตารางราคาเรือ และตารางราคาผู้เชี่ยวชาญ มีพื้นหลังใหม่เฉพาะสัปดาห์ แผ่นเทาสำหรับโฟกัส และขอบดำของหัวข้อ ข้อความและสองตารางยังแก้ไขได้ ภาพ Game view ภายในสไลด์เป็น screenshot

[ตัวอย่างที่ตรวจแล้วใน Canva](https://www.canva.com/d/K6yGkTjfzCaiFtj) เป็นไฟล์นำเข้าชั่วคราว `DAHbf3jtV7U` สำหรับต่อท้ายไฟล์เดิม ไม่ใช่ไฟล์หลักทดแทน

**รออนุมัติรายการเพิ่มหน้า:** ต่อท้าย Canva เดิม `DAHYPT2j2ko` จาก 95 เป็น 100 หน้า โดยเพิ่มหน้า 96–100 ตามลำดับ แก้ปกเป็น `Week 1–13 / DOC Week 1–8, 10–13` และชื่อไฟล์เป็น `Frontier & Crown — Weekly Design Progress Week 1–13` เงื่อนไขของเครื่องมือ Canva กำหนดให้แสดงตัวอย่างและได้รับการอนุมัติรายการที่แน่นอนก่อน merge/commit จึงยังไม่ได้เปลี่ยนไฟล์หลัก

ไฟล์แก้ไขได้: [Week 13 PPTX](../../deliverables/weeks/Week13/Week13_Europe_Purchase_Training.pptx)

Assignment 13 ต้องเล่น Demo ล่าสุดของอาจารย์ แล้วเขียนข้อเสนอแนะเชิง Educational Serious Game อย่างน้อย 600 คำด้วยสำนวนผู้เรียน ใช้ AI เป็นที่ปรึกษาได้ ยังไม่ได้รับประสบการณ์และข้อความร่างจากผู้ใช้ จึงยังไม่ได้เขียนรายงานส่วนตัวหรือส่ง A13 ใน Teams สไลด์ทางเทคนิคนี้ไม่ทดแทนรายงานดังกล่าว

อัปเดต 28 พฤศจิกายน: ชุดแก้ Unity Week 13 ถูก push Git พร้อมการแก้ไอคอนงานและภาพเปิดเกมตาม DOC 14 แล้ว ดู [ผลแก้และหลักฐานล่าสุด](../fixes/2026-11-28-manual-alignment.md) และ [สถานะเผยแพร่](../fixes/2026-11-28/delivery-status.json) ส่วน Canva เดิมยังรออนุมัติ merge ตามรายการด้านบน และยังไม่ได้ส่ง Assignment 13 ใน Teams งาน A9–A12 ที่ส่งแล้วไม่ถูกเปลี่ยน

## แหล่งอ้างอิง

- [คู่มืออาจารย์ DOC Week 13](https://docs.google.com/document/d/1NsBjHvkrKcvsueD1rh744pW0UhJ5y31fyJU96eOS_Fw/edit) หัวข้อ Purchase และ Train
- Teams `69_1_GI334_429B`, Assignment 13 ID `899373de-2d0f-44d1-a9ec-ac42a56eaf43` อ่านโจทย์จริงซ้ำในวันที่ตรวจ
- ไฟล์ baseline ก่อนงาน: Git `4a33a16e4a07d73d820210ad16c6a25ab2d9aa13` และสำเนา scene ก่อนแก้ที่ `Temp/restore/week13/Map01.unity`
