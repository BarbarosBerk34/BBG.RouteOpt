import os
import json
import docx
from docx.shared import Inches, Pt, RGBColor, Cm
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import parse_xml, OxmlElement
from docx.oxml.ns import nsdecls, qn
from PIL import Image

import report_helpers
import report_texts

def build_report():
    print("Starting RouteOpt Proje Raporu V5 generation...")
    
    # 1. Load source data
    with open('extracted_source_data.json', 'r', encoding='utf-8') as f:
        src_data = json.load(f)
    paragraphs = src_data['paragraphs']
    tables = src_data['tables']
    
    # 2. Initialize document
    doc = docx.Document()
    
    # Page setup - Margins: Top 3.0cm, Bottom 2.0cm, Left 2.75cm, Right 2.75cm
    section = doc.sections[0]
    section.top_margin = Cm(3.0)
    section.bottom_margin = Cm(2.0)
    section.left_margin = Cm(2.75)
    section.right_margin = Cm(2.75)
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    
    # Configure default Normal style
    style_normal = doc.styles['Normal']
    style_normal.font.name = 'Times New Roman'
    style_normal.font.size = Pt(12)
    style_normal.font.color.rgb = RGBColor(0x11, 0x18, 0x27)
    style_normal.paragraph_format.line_spacing = 1.5
    style_normal.paragraph_format.space_after = Pt(6)
    style_normal.paragraph_format.space_before = Pt(0)
    style_normal.paragraph_format.first_line_indent = Inches(0)
    
    # Helper to add paragraphs
    def add_p(text, bold=False, italic=False, align=WD_ALIGN_PARAGRAPH.LEFT, space_before=0, space_after=6, line_spacing=1.5):
        p = doc.add_paragraph()
        p.alignment = align
        p.paragraph_format.space_before = Pt(space_before)
        p.paragraph_format.space_after = Pt(space_after)
        p.paragraph_format.line_spacing = line_spacing
        run = p.add_run(text)
        run.bold = bold
        run.italic = italic
        run.font.name = 'Times New Roman'
        run.font.size = Pt(12)
        return p

    def add_h1(text):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(18)
        p.paragraph_format.space_after = Pt(12)
        p.paragraph_format.keep_with_next = True
        run = p.add_run(text)
        run.bold = True
        run.font.name = 'Times New Roman'
        run.font.size = Pt(14)
        run.font.color.rgb = RGBColor(0x0F, 0x17, 0x2A)
        return p

    def add_h2(text):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.space_before = Pt(14)
        p.paragraph_format.space_after = Pt(6)
        p.paragraph_format.keep_with_next = True
        run = p.add_run(text)
        run.bold = True
        run.font.name = 'Times New Roman'
        run.font.size = Pt(12)
        run.font.color.rgb = RGBColor(0x0F, 0x17, 0x2A)
        return p

    def add_h3(text):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.space_before = Pt(10)
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.keep_with_next = True
        run = p.add_run(text)
        run.bold = True
        run.font.name = 'Times New Roman'
        run.font.size = Pt(12)
        run.font.color.rgb = RGBColor(0x1E, 0x29, 0x3B)
        return p

    def add_fig(img_path, caption, fig_num, max_w=15.2, max_h=17.5):
        im = Image.open(img_path)
        w_px, h_px = im.size
        aspect = h_px / w_px
        
        target_w = max_w
        target_h = target_w * aspect
        if target_h > max_h:
            target_h = max_h
            target_w = target_h / aspect
            
        p_img = doc.add_paragraph()
        p_img.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_img.paragraph_format.space_before = Pt(8)
        p_img.paragraph_format.space_after = Pt(4)
        p_img.paragraph_format.keep_with_next = True
        p_img.add_run().add_picture(img_path, width=Cm(target_w), height=Cm(target_h))
        
        p_cap = doc.add_paragraph()
        p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_cap.paragraph_format.space_before = Pt(2)
        p_cap.paragraph_format.space_after = Pt(14)
        r_bold = p_cap.add_run(f"Şekil {fig_num}. ")
        r_bold.bold = True
        r_bold.font.name = 'Times New Roman'
        r_bold.font.size = Pt(10.5)
        r_txt = p_cap.add_run(caption)
        r_txt.font.name = 'Times New Roman'
        r_txt.font.size = Pt(10.5)

    def add_styled_table(caption, table_num, headers, data, col_widths):
        # Table caption
        p_cap = doc.add_paragraph()
        p_cap.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p_cap.paragraph_format.space_before = Pt(12)
        p_cap.paragraph_format.space_after = Pt(4)
        p_cap.paragraph_format.keep_with_next = True
        r_bold = p_cap.add_run(f"Tablo {table_num}. ")
        r_bold.bold = True
        r_bold.font.name = 'Times New Roman'
        r_bold.font.size = Pt(11)
        r_txt = p_cap.add_run(caption)
        r_txt.font.name = 'Times New Roman'
        r_txt.font.size = Pt(11)
        
        # Create table
        table = doc.add_table(rows=len(data) + 1, cols=len(headers))
        table.alignment = WD_TABLE_ALIGNMENT.CENTER
        report_helpers.set_table_borders(table)
        
        # Header row
        hdr_row = table.rows[0]
        # Repeat header on new page
        trPr = hdr_row._tr.get_or_add_trPr()
        trPr.append(parse_xml(f'<w:tblHeader {nsdecls("w")}/>'))
        
        for idx, text in enumerate(headers):
            cell = hdr_row.cells[idx]
            cell.width = Cm(col_widths[idx])
            report_helpers.set_cell_background(cell, "1E3A8A")
            report_helpers.set_cell_margins(cell, top=100, bottom=100, left=120, right=120)
            p = cell.paragraphs[0]
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(2)
            p.paragraph_format.space_after = Pt(2)
            p.paragraph_format.line_spacing = 1.0
            r = p.add_run(text)
            r.bold = True
            r.font.name = 'Times New Roman'
            r.font.size = Pt(10)
            r.font.color.rgb = RGBColor(0xFF, 0xFF, 0xFF)
            
        # Data rows
        for row_idx, row_data in enumerate(data):
            row = table.rows[row_idx + 1]
            # CantSplit
            r_trPr = row._tr.get_or_add_trPr()
            r_trPr.append(parse_xml(f'<w:cantSplit {nsdecls("w")}/>'))
            
            bg_color = "F8FAFC" if row_idx % 2 == 1 else "FFFFFF"
            for col_idx, cell_value in enumerate(row_data):
                cell = row.cells[col_idx]
                cell.width = Cm(col_widths[col_idx])
                if bg_color != "FFFFFF":
                    report_helpers.set_cell_background(cell, bg_color)
                report_helpers.set_cell_margins(cell, top=80, bottom=80, left=120, right=120)
                p = cell.paragraphs[0]
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER if col_idx == 0 or len(str(cell_value)) < 12 else WD_ALIGN_PARAGRAPH.LEFT
                p.paragraph_format.space_before = Pt(2)
                p.paragraph_format.space_after = Pt(2)
                p.paragraph_format.line_spacing = 1.15
                r = p.add_run(str(cell_value))
                r.font.name = 'Times New Roman'
                r.font.size = Pt(9.5)
                r.font.color.rgb = RGBColor(0x1F, 0x29, 0x37)
                
        p_space = doc.add_paragraph()
        p_space.paragraph_format.space_before = Pt(0)
        p_space.paragraph_format.space_after = Pt(6)

    # ==================== 1. COVER PAGE (DIŞ KAPAK) ====================
    print("Writing Cover Page...")
    add_p(report_texts.FRONT_MATTER['university'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=24, space_after=4)
    add_p(report_texts.FRONT_MATTER['faculty'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=4)
    add_p(report_texts.FRONT_MATTER['department'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=24)
    add_p(report_texts.FRONT_MATTER['degree'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=12, space_after=48)
    
    # Project Title
    p_title = add_p(report_texts.FRONT_MATTER['title'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=24, space_after=72, line_spacing=1.3)
    p_title.runs[0].font.size = Pt(13.5)
    
    add_p("HAZIRLAYAN", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=36, space_after=4)
    add_p(f"{report_texts.FRONT_MATTER['author']} ({report_texts.FRONT_MATTER['student_id']})", bold=False, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=24)
    
    add_p("DANIŞMAN ÖĞRETİM ÜYESİ", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=12, space_after=4)
    add_p(report_texts.FRONT_MATTER['advisor'], bold=False, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=48)
    
    add_p(report_texts.FRONT_MATTER['city_year'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=24, space_after=0)
    
    doc.add_page_break()

    # ==================== 2. ETİK BEYAN ====================
    print("Writing Ethics Statement...")
    add_h1("ETİK İLKELERE UYGUNLUK BEYANI")
    add_p(report_texts.FRONT_MATTER['ethics'], align=WD_ALIGN_PARAGRAPH.JUSTIFY, space_before=24, space_after=48)
    add_p(report_texts.FRONT_MATTER['author'], bold=True, align=WD_ALIGN_PARAGRAPH.RIGHT, space_before=24, space_after=0)
    
    doc.add_page_break()

    # ==================== 3. ÖZET ====================
    print("Writing Abstract (TR)...")
    add_h1("ÖZET")
    add_p(report_texts.FRONT_MATTER['title'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=12)
    add_p(f"{report_texts.FRONT_MATTER['author']}", align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=4)
    add_p(f"{report_texts.FRONT_MATTER['university']}, {report_texts.FRONT_MATTER['department']}", align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=18)
    add_p(report_texts.FRONT_MATTER['abstract_tr'], align=WD_ALIGN_PARAGRAPH.JUSTIFY, space_before=6, space_after=18)
    
    p_kw = add_p("", space_before=12, space_after=6)
    r_kw_bold = p_kw.add_run("Anahtar Kelimeler: ")
    r_kw_bold.bold = True
    p_kw.add_run(report_texts.FRONT_MATTER['keywords_tr'])
    
    p_adv = add_p("", space_before=6, space_after=0)
    r_adv_bold = p_adv.add_run("Danışman: ")
    r_adv_bold.bold = True
    p_adv.add_run(report_texts.FRONT_MATTER['advisor'])
    
    doc.add_page_break()

    # ==================== 4. ABSTRACT ====================
    print("Writing Abstract (EN)...")
    add_h1("ABSTRACT")
    add_p(report_texts.FRONT_MATTER['title_en'], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=12)
    add_p(f"{report_texts.FRONT_MATTER['author']}", align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=4)
    add_p(f"Ahmet Yesevi University, Management Information Systems", align=WD_ALIGN_PARAGRAPH.CENTER, space_before=0, space_after=18)
    add_p(report_texts.FRONT_MATTER['abstract_en'], align=WD_ALIGN_PARAGRAPH.JUSTIFY, space_before=6, space_after=18)
    
    p_kw_en = add_p("", space_before=12, space_after=6)
    r_kw_en_bold = p_kw_en.add_run("Keywords: ")
    r_kw_en_bold.bold = True
    p_kw_en.add_run(report_texts.FRONT_MATTER['keywords_en'])
    
    p_adv_en = add_p("", space_before=6, space_after=0)
    r_adv_en_bold = p_adv_en.add_run("Advisor: ")
    r_adv_en_bold.bold = True
    p_adv_en.add_run(report_texts.FRONT_MATTER['advisor'])
    
    doc.add_page_break()

    # ==================== 5. İÇİNDEKİLER ====================
    print("Writing Table of Contents...")
    add_h1("İÇİNDEKİLER")
    
    toc_items = [
        ("ETİK İLKELERE UYGUNLUK BEYANI", "ii"),
        ("ÖZET", "iii"),
        ("ABSTRACT", "iv"),
        ("İÇİNDEKİLER", "v"),
        ("ŞEKİLLER LİSTESİ", "vii"),
        ("TABLOLAR LİSTESİ", "viii"),
        ("SİMGELER VE KISALTMALAR", "ix"),
        ("BÖLÜM I GİRİŞ", "11"),
        ("1.1. Problem", "11"),
        ("1.2. Araştırmanın Amacı", "12"),
        ("1.3. Araştırmanın Önemi", "13"),
        ("1.4. Sayıltılar", "14"),
        ("1.5. Sınırlılıklar", "14"),
        ("1.6. Tanımlar", "15"),
        ("BÖLÜM II KAVRAMSAL ÇERÇEVE VE LİTERATÜR TARAMASI", "17"),
        ("2.1. Depo Yönetimi ve Sipariş Toplama Süreçleri", "17"),
        ("2.2. Depo İçi Rota Optimizasyonu ve Gezgin Satıcı Problemi (TSP)", "18"),
        ("2.3. Graf Teorisi ve En Kısa Yol Algoritmaları (Dijkstra)", "18"),
        ("2.4. Sezgisel ve Meta-Sezgisel Optimizasyon Yaklaşımları", "19"),
        ("2.5. Literatürdeki Karşılaştırmalı Çalışmalar ve Araştırma Boşluğu", "20"),
        ("BÖLÜM III YÖNTEM, SİSTEM ANALİZİ VE TASARIMI", "22"),
        ("3.1. Yazılım Geliştirme Yöntemi", "22"),
        ("3.2. Gereksinim Analizi", "23"),
        ("3.2.1. Paydaşlar ve Kullanıcılar", "24"),
        ("3.2.2. Fonksiyonel Gereksinimler", "24"),
        ("3.2.3. Fonksiyonel Olmayan Gereksinimler", "27"),
        ("3.2.4. Kullanım Senaryoları", "28"),
        ("3.2.5. İş Kuralları ve Kısıtlar", "29"),
        ("3.2.6. Kullanım Senaryosu Modeli ve UML Use Case Diyagramı", "31"),
        ("3.3. Sistem Tasarımı ve Mimarisi", "32"),
        ("3.3.1. Yazılım Mimarisi ve Katmanlı Yapı", "32"),
        ("3.3.2. Veri Modeli ve Veritabanı Tasarımı", "35"),
        ("3.3.3. Depo Graf Modeli ve Topolojik Yapı", "41"),
        ("3.3.4. Algoritma Tasarımları ve Karşılaştırma Ölçütleri", "43"),
        ("3.3.5. Süreç ve Etkileşim Tasarımları", "46"),
        ("3.3.6. Kullanıcı Arayüzü Tasarımları", "49"),
        ("BÖLÜM IV SİSTEM GERÇEKLEŞTİRİMİ VE MEVCUT GELİŞTİRME DURUMU", "61"),
        ("4.1. Geliştirme Ortamı ve Teknoloji Altyapısı", "61"),
        ("4.2. Gerçekleştirilen Bileşenler ve Doğrulama", "61"),
        ("4.3. Tasarlanan ve Planlanan Bileşenler", "62"),
        ("4.4. Teknik Doğrulama, Doğrulanamayan Hususlar ve Sınır Durumları", "63"),
        ("BÖLÜM V SONUÇ, TARTIŞMA VE ÖNERİLER", "65"),
        ("5.1. Sonuç", "65"),
        ("5.2. Tartışma ve Değerlendirme", "65"),
        ("5.3. Gelecek Çalışmalar ve Öneriler", "66"),
        ("KAYNAKÇA", "67")
    ]
    
    for title, pg in toc_items:
        p_t = doc.add_paragraph()
        p_t.paragraph_format.line_spacing = 1.15
        p_t.paragraph_format.space_before = Pt(1)
        p_t.paragraph_format.space_after = Pt(1)
        is_bold = title.startswith("BÖLÜM") or title in ["ETİK İLKELERE UYGUNLUK BEYANI", "ÖZET", "ABSTRACT", "İÇİNDEKİLER", "ŞEKİLLER LİSTESİ", "TABLOLAR LİSTESİ", "SİMGELER VE KISALTMALAR", "KAYNAKÇA"]
        r_t = p_t.add_run(title)
        r_t.bold = is_bold
        r_t.font.name = 'Times New Roman'
        r_t.font.size = Pt(11)
        
        # Add tab and page number
        r_tab = p_t.add_run(f"\t{pg}")
        r_tab.bold = is_bold
        r_tab.font.name = 'Times New Roman'
        r_tab.font.size = Pt(11)
        
    doc.add_page_break()

    # ==================== 6. ŞEKİLLER LİSTESİ ====================
    print("Writing List of Figures...")
    add_h1("ŞEKİLLER LİSTESİ")
    
    figures_list = [
        ("Şekil 3.1. RouteOpt Sistem Kullanım Senaryosu (Use Case) Diyagramı", "32"),
        ("Şekil 3.2. RouteOpt Katmanlı Mimari ve Bileşen Bağımlılıkları Diyagramı", "35"),
        ("Şekil 3.3. RouteOpt UML Sınıf Diyagramı (Gerçekleştirilen ve Tasarlanan Sınıflar)", "39"),
        ("Şekil 3.4. Mevcut Veritabanı Şeması Varlık-İlişki Diyagramı (ERD - Gerçekleştirilmiş)", "40"),
        ("Şekil 3.5. Hedeflenen RouteOpt İlişkisel Veri Modeli Diyagramı (ERD - Hedeflenen)", "41"),
        ("Şekil 3.6. Depo Yerleşiminin Kaydedilmesi Sıralama Diyagramı (Senaryo A)", "47"),
        ("Şekil 3.7. Sipariş Rota Optimizasyonu Sıralama Diyagramı (Senaryo B - Tasarım)", "48"),
        ("Şekil 3.8. Rota Optimizasyonu ve Hata Yönetimi Süreç Akışı (Activity) Diyagramı", "49"),
        ("Şekil 3.9. RouteOpt Kontrol Paneli ve Operasyonel Genel Bakış Arayüz Tasarımı (Google Stitch Tasarımı)", "51"),
        ("Şekil 3.10. Depo Yerleşimi ve 18x12 Izgara Düzenleyicisi Arayüz Tasarımı (Google Stitch Tasarımı)", "52"),
        ("Şekil 3.11. Ürün ve Toplama Noktası Tanımlama Arayüz Tasarımı (Google Stitch Tasarımı)", "53"),
        ("Şekil 3.12. Sipariş Yönetimi ve Kalem Listeleme Arayüz Tasarımı (Google Stitch Tasarımı)", "54"),
        ("Şekil 3.13. Rota Optimizasyonu Çalıştırma ve Algoritma Kıyaslama Arayüz Tasarımı (Google Stitch Tasarımı)", "55"),
        ("Şekil 3.14. Rota Detayları, Adım Adım Toplama Sırası ve 2D Güzergâh Arayüz Tasarımı (Google Stitch Tasarımı)", "56"),
        ("Şekil 3.15. Optimizasyon Geçmişi ve Sonuç İnceleme Arayüz Tasarımı (Google Stitch Tasarımı)", "57"),
        ("Şekil 3.16. Akademik Deney Senaryoları ve Parametre Yapılandırma Arayüz Tasarımı (Google Stitch Tasarımı)", "58"),
        ("Şekil 3.17. Deney Çalıştırma Sonuçları ve Kıyaslamalı Performans Analizi Arayüz Tasarımı (Google Stitch Tasarımı)", "59"),
        ("Şekil 3.18. Kullanıcı ve Rol/Yetki Yönetimi Arayüz Tasarımı (Google Stitch Tasarımı)", "60")
    ]
    
    for fig_title, fig_pg in figures_list:
        p_f = doc.add_paragraph()
        p_f.paragraph_format.line_spacing = 1.15
        p_f.paragraph_format.space_before = Pt(1)
        p_f.paragraph_format.space_after = Pt(1)
        r_f = p_f.add_run(fig_title)
        r_f.font.name = 'Times New Roman'
        r_f.font.size = Pt(11)
        r_f_tab = p_f.add_run(f"\t{fig_pg}")
        r_f_tab.font.name = 'Times New Roman'
        r_f_tab.font.size = Pt(11)
        
    doc.add_page_break()

    # ==================== 7. TABLOLAR LİSTESİ ====================
    print("Writing List of Tables...")
    add_h1("TABLOLAR LİSTESİ")
    
    tables_list = [
        ("Tablo 3.1. RouteOpt Fonksiyonel Gereksinimleri (FR-001–FR-036)", "25"),
        ("Tablo 3.2. RouteOpt Fonksiyonel Olmayan Gereksinimleri (NFR-001–NFR-013)", "27"),
        ("Tablo 3.3. Temel Kullanım Senaryoları (UC-001–UC-013)", "28"),
        ("Tablo 3.4. Temel İş Kuralları ve Kısıtlar (BR-001–BR-018)", "29"),
        ("Tablo 4.1. RouteOpt Bileşenleri Geliştirme Durumu Matrisi", "63")
    ]
    
    for tab_title, tab_pg in tables_list:
        p_tb = doc.add_paragraph()
        p_tb.paragraph_format.line_spacing = 1.15
        p_tb.paragraph_format.space_before = Pt(1)
        p_tb.paragraph_format.space_after = Pt(1)
        r_tb = p_tb.add_run(tab_title)
        r_tb.font.name = 'Times New Roman'
        r_tb.font.size = Pt(11)
        r_tb_tab = p_tb.add_run(f"\t{tab_pg}")
        r_tb_tab.font.name = 'Times New Roman'
        r_tb_tab.font.size = Pt(11)
        
    doc.add_page_break()

    # ==================== 8. SİMGELER VE KISALTMALAR ====================
    print("Writing Symbols and Abbreviations...")
    add_h1("SİMGELER VE KISALTMALAR")
    
    abbrevs = [
        ("2D", "İki Boyutlu (Two-Dimensional)"),
        ("ACO", "Karınca Kolonisi Optimizasyonu (Ant Colony Optimization)"),
        ("AJAX", "Asenkron JavaScript ve XML (Asynchronous JavaScript and XML)"),
        ("API", "Uygulama Programlama Arayüzü (Application Programming Interface)"),
        ("ASP.NET", "Aktif Sunucu Sayfaları Ağ Çatısı (Active Server Pages .NET)"),
        ("BFS", "Genişlik Öncelikli Arama (Breadth-First Search)"),
        ("BR", "İş Kuralı (Business Rule)"),
        ("CRUD", "Oluştur, Oku, Güncelle, Sil (Create, Read, Update, Delete)"),
        ("CVRP", "Kapasite Kısıtlı Araç Rotalama Problemi (Capacitated Vehicle Routing Problem)"),
        ("DTO", "Veri Transfer Nesnesi (Data Transfer Object)"),
        ("EF Core", "Entity Framework Core (Nesne-İlişkisel Haritalama Çatısı)"),
        ("ERD", "Varlık-İlişki Diyagramı (Entity Relationship Diagram)"),
        ("FK", "Yabancı Anahtar (Foreign Key)"),
        ("FR", "Fonksiyonel Gereksinim (Functional Requirement)"),
        ("GA", "Genetik Algoritma (Genetic Algorithm)"),
        ("JSON", "JavaScript Nesne Gösterimi (JavaScript Object Notation)"),
        ("MVC", "Model-Görünüm-Denetleyici (Model-View-Controller)"),
        ("NFR", "Fonksiyonel Olmayan Gereksinim (Non-Functional Requirement)"),
        ("NN", "En Yakın Komşu Algoritması (Nearest Neighbor)"),
        ("NP-hard", "Polinom Zamanda Çözülemeyen Zor Problem (Non-deterministic Polynomial-time hard)"),
        ("OPRP", "Sipariş Toplayıcı Rotalama Problemi (Order Picker Routing Problem)"),
        ("PK", "Birincil Anahtar (Primary Key)"),
        ("SKU", "Stok Tutma Birimi (Stock Keeping Unit)"),
        ("SQL", "Yapılandırılmış Sorgu Dili (Structured Query Language)"),
        ("SVG", "Ölçeklenebilir Vektör Grafikleri (Scalable Vector Graphics)"),
        ("TSP", "Gezgin Satıcı Problemi (Traveling Salesperson Problem)"),
        ("UC", "Kullanım Senaryosu (Use Case)"),
        ("UI", "Kullanıcı Arayüzü (User Interface)"),
        ("UML", "Birleşik Modelleme Dili (Unified Modeling Language)"),
        ("VRP", "Araç Rotalama Problemi (Vehicle Routing Problem)"),
        ("WMS", "Depo Yönetim Sistemi (Warehouse Management System)")
    ]
    
    table_abbr = doc.add_table(rows=len(abbrevs) + 1, cols=2)
    table_abbr.alignment = WD_TABLE_ALIGNMENT.CENTER
    report_helpers.set_table_borders(table_abbr)
    
    # Header
    hdr_abbr = table_abbr.rows[0]
    for idx, text in enumerate(["Kısaltma / Simge", "Açıklama"]):
        cell = hdr_abbr.cells[idx]
        cell.width = Cm(4.0 if idx == 0 else 11.2)
        report_helpers.set_cell_background(cell, "1E3A8A")
        report_helpers.set_cell_margins(cell, top=100, bottom=100, left=120, right=120)
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER if idx == 0 else WD_ALIGN_PARAGRAPH.LEFT
        r = p.add_run(text)
        r.bold = True
        r.font.name = 'Times New Roman'
        r.font.size = Pt(10)
        r.font.color.rgb = RGBColor(0xFF, 0xFF, 0xFF)
        
    for idx, (abbr, desc) in enumerate(abbrevs):
        row = table_abbr.rows[idx + 1]
        bg = "F8FAFC" if idx % 2 == 1 else "FFFFFF"
        for c_idx, val in enumerate([abbr, desc]):
            cell = row.cells[c_idx]
            cell.width = Cm(4.0 if c_idx == 0 else 11.2)
            if bg != "FFFFFF":
                report_helpers.set_cell_background(cell, bg)
            report_helpers.set_cell_margins(cell, top=60, bottom=60, left=120, right=120)
            p = cell.paragraphs[0]
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER if c_idx == 0 else WD_ALIGN_PARAGRAPH.LEFT
            r = p.add_run(val)
            r.bold = (c_idx == 0)
            r.font.name = 'Times New Roman'
            r.font.size = Pt(9.5)
            
    doc.add_page_break()

    # ==================== 9. BÖLÜM I — GİRİŞ ====================
    print("Writing BÖLÜM I...")
    # Add BÖLÜM I and existing text (paragraphs 0 to 73 from source)
    for p_obj in paragraphs:
        idx = p_obj['index']
        txt = p_obj['text'].strip()
        if not txt:
            continue
        if idx > 73:
            break
            
        if txt == "BÖLÜM I":
            add_h1("BÖLÜM I\nGİRİŞ")
        elif txt == "GİRİŞ":
            continue
        elif txt.startswith("1.1."):
            add_h2(txt)
        elif txt.startswith("1.2."):
            add_h2(txt)
        elif txt.startswith("1.3."):
            add_h2(txt)
        elif txt.startswith("1.4."):
            add_h2(txt)
        elif txt.startswith("1.5."):
            add_h2(txt)
        elif txt.startswith("1.6."):
            add_h2(txt)
        else:
            add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
            
    doc.add_page_break()

    # ==================== 10. BÖLÜM II — KAVRAMSAL ÇERÇEVE ====================
    print("Writing BÖLÜM II...")
    for line in report_texts.BOLUM_II_TEXT.strip().splitlines():
        txt = line.strip()
        if not txt:
            continue
        if txt.startswith("BÖLÜM II"):
            add_h1("BÖLÜM II\nKAVRAMSAL ÇERÇEVE VE LİTERATÜR TARAMASI")
        elif txt.startswith("KAVRAMSAL ÇERÇEVE"):
            continue
        elif txt.startswith("2.") and any(txt.startswith(f"2.{i}.") for i in range(1, 10)):
            add_h2(txt)
        else:
            add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
            
    doc.add_page_break()

    # ==================== 11. BÖLÜM III — YÖNTEM, SİSTEM ANALİZİ VE TASARIMI ====================
    print("Writing BÖLÜM III...")
    add_h1("BÖLÜM III\nYÖNTEM, SİSTEM ANALİZİ VE TASARIMI")
    
    # 3.1 Yazılım Geliştirme Yöntemi
    add_h2("3.1. Yazılım Geliştirme Yöntemi")
    for p_obj in paragraphs:
        if 74 <= p_obj['index'] <= 83:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.1."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # 3.2 Gereksinim Analizi
    add_h2("3.2. Gereksinim Analizi")
    for p_obj in paragraphs:
        if 84 <= p_obj['index'] <= 87:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # 3.2.1 Paydaşlar ve Kullanıcılar
    add_h3("3.2.1. Paydaşlar ve Kullanıcılar")
    for p_obj in paragraphs:
        if 88 <= p_obj['index'] <= 95:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2.1."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # 3.2.2 Fonksiyonel Gereksinimler
    add_h3("3.2.2. Fonksiyonel Gereksinimler")
    for p_obj in paragraphs:
        if 96 <= p_obj['index'] <= 99:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2.2.") and not txt.startswith("Tablo"):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # Tablo 3.1
    print("Adding Tablo 3.1 (FR-001 - FR-036)...")
    fr_headers = tables[0][0]
    fr_data = tables[0][1:]
    add_styled_table("RouteOpt Fonksiyonel Gereksinimleri", "3.1", fr_headers, fr_data, [2.2, 13.0])
    
    # 3.2.3 Fonksiyonel Olmayan Gereksinimler
    add_h3("3.2.3. Fonksiyonel Olmayan Gereksinimler")
    for p_obj in paragraphs:
        if 100 <= p_obj['index'] <= 103:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2.3.") and not txt.startswith("Tablo"):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # Tablo 3.2
    print("Adding Tablo 3.2 (NFR-001 - NFR-013)...")
    nfr_headers = tables[1][0]
    nfr_data = tables[1][1:]
    add_styled_table("RouteOpt Fonksiyonel Olmayan Gereksinimleri", "3.2", nfr_headers, nfr_data, [2.2, 13.0])
    
    # 3.2.4 Kullanım Senaryoları
    add_h3("3.2.4. Kullanım Senaryoları")
    for p_obj in paragraphs:
        if 104 <= p_obj['index'] <= 105:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2.4.") and not txt.startswith("Tablo"):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # Tablo 3.3
    print("Adding Tablo 3.3 (UC-001 - UC-013)...")
    uc_headers = tables[2][0]
    uc_data = tables[2][1:]
    add_styled_table("Temel Kullanım Senaryoları", "3.3", uc_headers, uc_data, [2.0, 8.2, 5.0])
    
    # Narrative UC details from existing text
    for p_obj in paragraphs:
        if 107 <= p_obj['index'] <= 127:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("Tablo"):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # 3.2.5 İş Kuralları ve Kısıtlar
    add_h3("3.2.5. İş Kuralları ve Kısıtlar")
    for p_obj in paragraphs:
        if 128 <= p_obj['index'] <= 129:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.2.5.") and not txt.startswith("Tablo"):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # Tablo 3.4
    print("Adding Tablo 3.4 (BR-001 - BR-018)...")
    br_headers = tables[3][0]
    br_data = tables[3][1:]
    add_styled_table("Temel İş Kuralları ve Kısıtlar", "3.4", br_headers, br_data, [2.2, 13.0])
    
    for p_obj in paragraphs:
        if 131 <= p_obj['index'] <= 132:
            txt = p_obj['text'].strip()
            if txt:
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    # 3.2.6 Kullanım Senaryosu Modeli ve UML Use Case Diyagramı
    add_h3("3.2.6. Kullanım Senaryosu Modeli ve UML Use Case Diyagramı")
    add_p(
        "RouteOpt sisteminin fonksiyonel kapsamı, kullanıcı rolleri ve bu rollerin sistemle olan etkileşimleri Birleşik Modelleme Dili "
        "(UML) standartlarına uygun olarak modellenmiştir. Sistemde dört birincil aktör yer almaktadır: Depo Yöneticisi (Warehouse Manager), "
        "Sipariş Toplama Personeli (Order Picker), Araştırmacı / Sistem Kullanıcısı (Researcher / Analyst) ve Sistem Yöneticisi (System Administrator). "
        "Depo Yöneticisi; depo yerleşimlerinin ızgara editöründe oluşturulması (UC-001), raf ve toplama noktalarının tanımlanması (UC-002), "
        "sipariş girişleri (UC-003) ve hesaplanan rotaların genel izlenmesinden sorumludur. Sipariş Toplama Personeli; kendisine atanan optimize rotayı "
        "harita üzerinde görselleştirme (UC-008) ve adım adım toplama listesini çıktı alarak fiziki toplama işlemini yürütme (UC-009) "
        "yetkilerine sahiptir. Araştırmacı; referans, Nearest Neighbor ve 2-opt rotalarını bağımsız veya karşılaştırmalı olarak koşturma (UC-004, UC-005, UC-006, UC-007), "
        "toplu deney senaryoları tasarlama (UC-010) ve kıyaslama sonuçlarını CSV/Excel formatında dışa aktarma (UC-011) işlemlerini gerçekleştirir. "
        "Sistem Yöneticisi ise kullanıcı hesapları, roller, yetkiler (UC-012) ve global sistem parametrelerinin yönetiminden (UC-013) sorumludur. "
        "Kullanım senaryoları arasındaki ilişkiler incelendiğinde; rota sonuçlarının karşılaştırılması (UC-007) her üç rota hesaplama senaryosunu zorunlu olarak içermekte (<<include>>), "
        "2-opt yerel arama algoritması Nearest Neighbor çıktısını girdi alarak rotayı genişletmekte (<<extend>>), harita görselleştirmesi (UC-008) ve toplama çıktısı (UC-009) "
        "ise optimizasyon sürecine opsiyonel uzantılar sağlamaktadır. Şekil 3.1'de sistemin genel UML Kullanım Senaryosu Diyagramı sunulmuştur.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/use_case_diagram.png', "RouteOpt Sistem Kullanım Senaryosu (Use Case) Diyagramı.", "3.1", max_w=15.2, max_h=16.0)

    # 3.3 Sistem Tasarımı ve Mimarisi
    add_h2("3.3. Sistem Tasarımı ve Mimarisi")
    
    # 3.3.1 Yazılım Mimarisi
    add_h3("3.3.1. Yazılım Mimarisi ve Katmanlı Yapı")
    for p_obj in paragraphs:
        if 133 <= p_obj['index'] <= 147:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.3.1."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    add_p(
        "RouteOpt sisteminin katmanlı mimari modeli ve katmanlar arasındaki bileşen bağımlılıkları Şekil 3.2'de detaylandırılmıştır. "
        "Mimari, Temiz Mimari (Clean Architecture) ve Sorumlulukların Ayrılığı (Separation of Concerns) prensiplerine tam uyumlu beş projeden oluşmaktadır. "
        "En iç katmanda yer alan `RouteOpt.Domain`, harici hiçbir çatıya bağımlı olmayan saf C# varlıklarını (`Warehouse`, `WarehouseCell`, `Product`, `PickingLocation`, "
        "`Order`, `OptimizationRun`, vb.) ve etki alanı sabitlerini (`WarehouseCellType`, `OrderStatus`, vb.) barındırır. "
        "`RouteOpt.Application` katmanı, servis sözleşmelerini (interfaces), veri transfer nesnelerini (DTOs), komut/sorgu işleyicilerini ve merkezi yetkilendirme "
        "kataloğunu (`PermissionCatalog`) içerir. `RouteOpt.Persistence` katmanı, Entity Framework Core 10.0 ve Fluent API konfigürasyonları aracılığıyla veri erişimini "
        "sağlar ve uygulama arayüzlerini somutlaştırır (`WarehouseService`, `WarehouseLayoutService`). `RouteOpt.Infrastructure` katmanı, bağımsız optimizasyon "
        "motorlarını (Dijkstra, Nearest Neighbor, 2-opt) ve akademik veri dışa aktarma servislerini bünyesinde toplar. En dıştaki `RouteOpt.WebUI` katmanı ise "
        "ASP.NET Core 10 MVC yapısında controller'lar, Otika Modern Light Admin Theme arayüzleri ve SVG harita çizim bileşenleriyle kullanıcı etkileşimini yönetir.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/layered_architecture.png', "RouteOpt Katmanlı Mimari ve Bileşen Bağımlılıkları Diyagramı.", "3.2", max_w=15.2, max_h=15.5)

    # 3.3.2 Veri Modeli ve Veritabanı Tasarımı
    add_h3("3.3.2. Veri Modeli ve Veritabanı Tasarımı")
    for p_obj in paragraphs:
        if 148 <= p_obj['index'] <= 180:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.3.2."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    add_p(
        "RouteOpt sisteminde veri modelinin nesne yönelimli yapısı ve ilişkisel şeması iki ayrı perspektifle belgelenmiştir. "
        "Şekil 3.3'te sunulan UML Sınıf Diyagramında, sistemdeki varlıklar 'Gerçekleştirilmiş Varlıklar (Implemented)' ve 'Tasarlanan ve Planlanan Varlıklar "
        "(Designed / Planned)' olarak açıkça ayrılmıştır. Tüm temel varlıklar denetim alanlarını (Id, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy) "
        "`BaseEntity` soyut sınıfından miras almaktadır. `Warehouse` varlığı ızgara hücreleriyle (`WarehouseCell`) bire-çok güçlü kompozisyon ilişkisine sahiptir. "
        "Toplama noktaları (`PickingLocation`) raf hücrelerine bağlanmakta ve her ürün (`Product`) tam olarak bir sabit toplama noktasıyla eşleşmektedir (1:N). "
        "Sipariş (`Order`), kalemleri (`OrderLine`) ile aggregate yapısını oluştururken; optimizasyon çalışmaları (`OptimizationRun`) ve algoritma sonuçları (`OptimizationResult`) "
        "çalıştırılan algoritmaların metriklerini ve JSON koordinat dizilerini saklamaktadır.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/class_diagram.png', "RouteOpt UML Sınıf Diyagramı (Gerçekleştirilen ve Tasarlanan Varlıklar).", "3.3", max_w=15.2, max_h=15.5)
    
    add_p(
        "Veritabanı ilişkileri ve kısıtları incelendiğinde iki düzeyli bir değerlendirme yapılmıştır. Şekil 3.4'te, projenin mevcut EF Core `InitialCreate` "
        "migration dosyası üzerinden kod seviyesinde oluşturulmuş ve doğrulanmış olan fiziksel veritabanı şeması (ERD - Implemented) sunulmuştur. Bu şemada "
        "`WarehouseTemplates`, `Warehouses`, `WarehouseCells`, `PickingLocations`, `Products` tabloları ile ASP.NET Core Identity güvenlik tabloları (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`) "
        "yer almaktadır. Şekil 3.5'te ise RouteOpt sisteminin hedeflediği, sipariş yönetimi, optimizasyon çalıştırmaları ve akademik deney senaryolarını da kapsayan "
        "tam ilişkisel veri modeli (ERD - Hedeflenen) gösterilmiştir. Tablolar arasındaki silme davranışları (`DeleteBehavior`), yetim kayıt oluşumunu engellemek ve "
        "veri bütünlüğünü korumak amacıyla tasarlanmıştır: Depo silindiğinde ızgara hücreleri kaskad (`Cascade`) olarak silinirken; üzerinde aktif adres veya ürün "
        "barındıran depo, hücre veya lokasyonların silinmesi `Restrict` kuralıyla kesin biçimde engellenmiştir. Geçmiş optimizasyon çalıştırmaları ise sipariş arşivlense dahi "
        "akademik inceleme amacıyla korunmaktadır.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/erd_implemented.png', "Mevcut Veritabanı Şeması Varlık-İlişki Diyagramı (ERD - Gerçekleştirilmiş).", "3.4", max_w=15.2, max_h=17.0)
    add_fig('diagrams/erd_target.png', "Hedeflenen RouteOpt İlişkisel Veri Modeli Diyagramı (ERD - Hedeflenen).", "3.5", max_w=15.2, max_h=16.0)

    # 3.3.3 Depo Graf Modeli
    add_h3("3.3.3. Depo Graf Modeli ve Topolojik Yapı")
    for p_obj in paragraphs:
        if 181 <= p_obj['index'] <= 195:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.3.3."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    add_p(
        "Topolojik Modelleme ve StorageRack - Walkway Kavramsal Ayrımı:\n"
        "Sistem gereksinimlerinde ürün toplama noktalarının yürünebilir koridor üzerinde bulunması kuralı ile `WarehouseLayoutService` kodunda toplama noktalarının "
        "`StorageRack` (raf) hücresine bağlanması arasındaki kavramsal ilişki dikkatle analiz edilmiştir. Depoculuk ve envanter yönetiminin fiziksel gerçekliğinde, "
        "ürünler koridorda yerde değil, depolama raflarında (`StorageRack`) dikey kat ve gözlerde saklanır. Buna karşılık sipariş toplayıcı personel rafların içine giremez; "
        "yalnızca yürünebilir koridor hücreleri (`Walkway`, `Depot`, `PackingStation`) üzerinde hareket edebilir. "
        "RouteOpt mimarisinde bu iki gereksinim şu şekilde uzlaştırılmıştır: "
        "1. Veritabanı ve envanter seviyesinde `PickingLocation`, ürünün fiziki olarak bulunduğu `StorageRack` hücresiyle ilişkilendirilir. "
        "2. `WarehouseAccessibilityValidator` servisi, raf hücresinin dört ana yönde (yukarı, aşağı, sol, sağ) en az bir yürünebilir koridor hücresine komşu olduğunu "
        "ve bu koridor hücresinin BFS (Breadth-First Search) aramasıyla Depot noktasından kesintisiz olarak erişilebilir olduğunu doğrular (PL-05 kuralı). "
        "3. Rota grafı oluşturulurken, graf düğümleri (V) yalnızca yürünebilir hücrelerden teşkil edilir. Bir raftan ürün toplanacağı zaman, personelin duracağı "
        "hedef nokta olarak rafın komşu koridor hücresi (erişim noktası / pick node) belirlenir. Bu sayede mevcut veri modeli ve kod yapısı bozulmadan, "
        "fiziksel envanter doğruluğu ile matematiksel graf erişilebilirliği mükemmel bir teknik tutarlılıkla sağlanmıştır.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )

    # 3.3.4 Algoritma Tasarımları
    add_h3("3.3.4. Algoritma Tasarımları ve Karşılaştırma Ölçütleri")
    for p_obj in paragraphs:
        if 196 <= p_obj['index'] <= 209:
            txt = p_obj['text'].strip()
            if txt and not txt.startswith("3.3.4."):
                add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
                
    add_p(
        "Algoritmik Hesaplama ve Zaman Karmaşıklığı Analizi:\n"
        "RouteOpt optimizasyon motorunda yer alan bileşenlerin teorik zaman karmaşıklıkları şöyledir:\n"
        "1. Depo Izgara Grafı ve Dijkstra En Kısa Yol Algoritması: Depodaki yürünebilir hücre sayısı |V| ve komşuluk kenarları |E| olmak üzere, "
        "öncelik kuyruğu (min-heap) kullanan Dijkstra algoritmasının tek kaynaklı çalışma karmaşıklığı O(|E| + |V| log |V|)'dir. "
        "Siparişte n adet toplama noktası ve 1 Depot bulunduğunda, (n + 1) kez Dijkstra çalıştırılarak (n + 1) x (n + 1) boyutundaki simetrik "
        "Mesafe Matrisi O(n · (|E| + |V| log |V|)) sürede inşa edilir.\n"
        "2. Nearest Neighbor (En Yakın Komşu) Sezgiseli: Mesafe matrisi üzerinden açgözlü seçimle tur oluşturma işlemi O(n^2) sürede tamamlanır.\n"
        "3. 2-opt Yerel İyileştirme Algoritması: Olası tüm kenar çiftlerinin (i, j) kontrol edilmesi O(n^2) adım gerektirir. İyileşme sağlandığı sürece "
        "çalışan algoritmanın pratik iterasyon sayısı k olmak üzere toplam zaman karmaşıklığı O(k · n^2) mertebesindedir. n ≤ 100 duraklı siparişler için "
        "bu süre modern işlemcilerde birkaç milisaniyenin altındadır.\n"
        "4. İyileşme Oranı Formülü: Referans rotaya göre elde edilen yüzde tasarruf aşağıdaki formülle hesaplanır:\n"
        "   İyileşme Oranı (%) = [ (D_referans - D_algoritma) / D_referans ] × 100\n"
        "Burada D_referans sipariş geliş sırasına göre toplanan rotanın mesafesi, D_algoritma ise NN veya NN+2-opt yöntemleriyle elde edilen toplam mesafedir.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )

    # 3.3.5 Süreç ve Etkileşim Tasarımları
    add_h3("3.3.5. Süreç ve Etkileşim Tasarımları (Sequence ve Activity Diyagramları)")
    add_p(
        "Sistemin dinamik davranışları ve bileşenler arasındaki mesajlaşma akışları iki sıralama (sequence) ve bir aktivite (activity) diyagramı ile modellenmiştir.\n\n"
        "Senaryo A — Depo Yerleşiminin Kaydedilmesi (Gerçekleştirilmiş Akış):\n"
        "Şekil 3.6'da gösterilen sıralama diyagramı, depo yöneticisinin istemci tarayıcıda 2D ızgara üzerinde yaptığı değişiklikleri atomik olarak sunucuya "
        "kaydetme sürecini gösterir. `WarehouseLayoutsController` gelen JSON verisini ve CSRF token'ını doğrular. Ardından `WarehouseLayoutService` çağrılır. "
        "Servis `RouteOptDbContext` üzerinde açık bir veritabanı işlemi (`BeginTransactionAsync`) başlatır. Depo boyut sınırları ve tekil Depot kuralı (BR-011) denetlenir. "
        "Aktif toplama noktalarının bulunduğu hücrelerin silinmediği veya `StorageRack` dışına dönüştürülmediği kontrol edilir. "
        "Güncellenen ve yeni eklenen hücreler işlenir, haritadan kaldırılan yetim hücreler silinir. `SaveChangesAsync` ve `CommitAsync` çağrılarıyla "
        "tüm yerleşim tek bir atomik transaction güvencesinde veritabanına yazılır ve kullanıcıya JSON başarı yanıtı döndürülür.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/sequence_diagram_a.png', "Depo Yerleşiminin Kaydedilmesi Sıralama Diyagramı (Senaryo A - Gerçekleştirilmiş).", "3.6", max_w=15.2, max_h=16.0)

    add_p(
        "Senaryo B — Sipariş Rota Optimizasyonu ve Karşılaştırmalı Hesaplama (Hedeflenen Tasarım):\n"
        "Şekil 3.7'de, sipariş rotasının algoritmik olarak optimize edilmesi süreci hedeflenen tasarım olarak sunulmuştur. Kullanıcı siparişi seçip "
        "optimizasyonu başlattığında, `RouteOptimizationController` ilgili siparişi, kalemleri ve ürün toplama noktalarını veritabanından çeker. "
        "`WarehouseGraphBuilder` servisi deponun yürünebilir hücrelerinden ağırlıklı grafı oluşturur. `DijkstraRoutingEngine` Depot ve toplama noktaları "
        "arasındaki en kısa yürüyüş yollarını ve mesafe matrisini hesaplar. Ardından Referans Rota mesafesi belirlenir, `NearestNeighborEngine` ile ilk tur üretilir "
        "ve `TwoOptImprovementEngine` ile 2-opt yerel araması koşturularak çapraz yollar çözülür. Sonuçlar (toplam mesafe, milisaniye cinsinden süre, iyileşme yüzdesi) "
        "hesaplanır, koordinat güzergâhı (`RoutePathJson`) oluşturulur ve veritabanına `OptimizationRun` ve `OptimizationResult` kayıtları olarak atomik kaydedilir. "
        "Nihai sonuçlar 2D interaktif harita ve toplama listesi olarak kullanıcıya sunulur.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/sequence_diagram_b.png', "Sipariş Rota Optimizasyonu Sıralama Diyagramı (Senaryo B - Hedeflenen Tasarım).", "3.7", max_w=15.2, max_h=16.0)

    add_p(
        "Rota Optimizasyonu Süreç Akışı (Activity Diagram):\n"
        "Şekil 3.8'de sunulan aktivite diyagramı, rota optimizasyon sürecinin uçtan uca karar ve kontrol akışını hata dallarıyla birlikte göstermektedir. "
        "Akış sipariş ve depo seçimiyle başlar; girdi doğrulama yapılır. Depo yerleşiminde Depot bulunmaması veya hücre sınır hataları durumunda süreç hata mesajıyla sonlandırılır. "
        "Sipariş kalemlerinin toplama noktaları doğrulanır; toplama noktası atanmamış ürün varsa işlem engellenir (FR-003, BR-004). "
        "Yürünebilir koridor grafı kurulduktan sonra, tüm toplama noktalarının Depot'tan erişilebilir olup olmadığı kontrol edilir; erişilemeyen durak varsa hata bildirilir. "
        "Erişilebilirlik onaylandıktan sonra Dijkstra ile mesafe matrisi çıkarılır; eşzamanlı olarak Referans Rota, Nearest Neighbor ve 2-opt çalıştırılır. "
        "Metrikler kıyaslanır, sonuçlar veritabanına kalıcı olarak yazılır ve 2D harita üzerinde görselleştirilerek süreç başarıyla tamamlanır.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    add_fig('diagrams/activity_diagram.png', "Rota Optimizasyonu ve Hata Yönetimi Süreç Akışı (Activity) Diyagramı.", "3.8", max_w=15.2, max_h=18.0)

    # 3.3.6 Kullanıcı Arayüzü Tasarımları
    add_h3("3.3.6. Kullanıcı Arayüzü Tasarımları (Google Stitch Tasarımları)")
    add_p(
        "RouteOpt sisteminin kullanıcı arayüzleri, lojistik operasyon merkezlerinin yüksek yoğunluklu bilgi izleme ve hızlı karar alma gereksinimleri "
        "doğrultusunda Google Stitch arayüz tasarım sistemi ile prototiplenmiştir. Aşağıda sunulan ekran tasarımları çalışan uygulamanın ekran görüntüleri değil; "
        "sistem tasarımı kapsamında hazırlanan, Otika Modern Light Admin Theme altyapısıyla geliştirilecek nihai kurumsal ekran tasarımlarıdır (Google Stitch tasarımları). "
        "Her ekran belirli bir RouteOpt işlevine ve kullanım senaryosuna karşılık gelmektedir:\n\n"
        "1. Depo ve Rota Genel Bakış Kontrol Paneli (Dashboard - Şekil 3.9): Depo doluluk oranları, aktif sipariş sayıları, günlük tamamlanan toplama turları "
        "ve algoritmaların sağladığı ortalama mesafe tasarrufunu özetleyen üst düzey yönetim ekranıdır.\n"
        "2. Depo Yerleşimi ve 18x12 Izgara Düzenleyicisi (Şekil 3.10): Depo koridorlarının, depolama raflarının, engellerin ve tekil Depot noktasının "
        "fırça paletiyle interaktif olarak çizildiği, hücre tipi kurallarının gerçek zamanlı denetlendiği 2D yerleşim editörüdür.\n"
        "3. Ürünler ve Toplama Noktaları Yönetimi (Şekil 3.11): SKU bazında ürünlerin depodaki raf ve göz adresleriyle eşleştirildiği, ürün ağırlık ve boyut "
        "bilgilerinin tanımlandığı ekrandır.\n"
        "4. Sipariş Yönetimi (Şekil 3.12): Müşteri siparişlerinin oluşturulduğu, kalem detaylarının görüntülendiği ve toplama durumlarının (`OrderStatus`) yönetildiği ekrandır.\n"
        "5. Rota Optimizasyonu Çalıştırma ve Karşılaştırma Ekranı (Şekil 3.13): Seçilen sipariş için Başlangıç Sırası, Nearest Neighbor ve 2-opt algoritmalarının "
        "aynı anda koşturulduğu; toplam mesafe, hesaplama süresi ve iyileşme oranlarının kıyaslamalı kartlar halinde sunulduğu ekrandır.\n"
        "6. Rota Detayları ve 2D Güzergâh Görselleştirme (Şekil 3.14): Hesaplanan en iyi rotanın 2D ızgara haritası üzerinde yön okları ve renkli yollarla çizildiği, "
        "personelin izleyeceği adım adım durak listesinin sıralandığı ekrandır.\n"
        "7. Optimizasyon Geçmişi (Şekil 3.15): Daha önce çalıştırılan tüm optimizasyon kayıtlarının, kullanılan parametrelerin ve elde edilen güzergâhların "
        "geriye dönük olarak incelenebildiği arşiv ekranıdır.\n"
        "8. Akademik Deney Senaryoları (Şekil 3.16): Farklı koridor düzenleri, sentetik sipariş sayıları ve ürün dağılımları tanımlayarak algoritmaların "
        "performansını test etmeye yarayan deney yapılandırma ekranıdır.\n"
        "9. Deney Çalıştırma Sonuçları ve Kıyaslama (Şekil 3.17): Toplu deney iterasyonlarının başarı durumunu, milisaniye cinsinden çalışma sürelerini ve "
        "grafiksel mesafe karşılaştırmalarını gösteren analitik ekrandır.\n"
        "10. Kullanıcı ve Rol/Yetki Yönetimi (Şekil 3.18): Sistemdeki kullanıcıların tanımlandığı, rollerin atandığı ve granüler izin anahtarlarının "
        "denetlendiği güvenlik yönetim ekranıdır.",
        align=WD_ALIGN_PARAGRAPH.JUSTIFY
    )
    
    # Adding Stitch UI Images
    stitch_base = 'stitch_designs/stitch_routeopt_depo_yerle_imi_y_netimi'
    add_fig(f"{stitch_base}/depo_ve_rota_genel_bak_revize/screen.png", "RouteOpt Kontrol Paneli ve Operasyonel Genel Bakış Arayüz Tasarımı (Google Stitch Tasarımı).", "3.9", max_w=15.0, max_h=17.0)
    add_fig(f"{stitch_base}/depo_yerle_imi_y_netimi_18x12_izgara_edit_r/screen.png", "Depo Yerleşimi ve 18x12 Izgara Düzenleyicisi Arayüz Tasarımı (Google Stitch Tasarımı).", "3.10", max_w=15.0, max_h=16.5)
    add_fig(f"{stitch_base}/r_nler_ve_toplama_noktalar_final/screen.png", "Ürün ve Toplama Noktası Tanımlama Arayüz Tasarımı (Google Stitch Tasarımı).", "3.11", max_w=15.0, max_h=16.0)
    add_fig(f"{stitch_base}/sipari_y_netimi_final/screen.png", "Sipariş Yönetimi ve Kalem Listeleme Arayüz Tasarımı (Google Stitch Tasarımı).", "3.12", max_w=15.0, max_h=16.0)
    add_fig(f"{stitch_base}/rota_optimizasyonu_final_revize/screen.png", "Rota Optimizasyonu Çalıştırma ve Algoritma Kıyaslama Arayüz Tasarımı (Google Stitch Tasarımı).", "3.13", max_w=14.5, max_h=17.0)
    add_fig(f"{stitch_base}/rota_detaylar_ve_toplama_s_ras/screen.png", "Rota Detayları, Adım Adım Toplama Sırası ve 2D Güzergâh Arayüz Tasarımı (Google Stitch Tasarımı).", "3.14", max_w=14.5, max_h=16.5)
    add_fig(f"{stitch_base}/optimizasyon_ge_mi_i_final_revize/screen.png", "Optimizasyon Geçmişi ve Sonuç İnceleme Arayüz Tasarımı (Google Stitch Tasarımı).", "3.15", max_w=14.5, max_h=16.5)
    add_fig(f"{stitch_base}/deney_senaryolar_final_revize/screen.png", "Akademik Deney Senaryoları ve Parametre Yapılandırma Arayüz Tasarımı (Google Stitch Tasarımı).", "3.16", max_w=15.0, max_h=16.0)
    add_fig(f"{stitch_base}/deney_al_t_rmalar_ve_sonu_lar_final_revize/screen.png", "Deney Çalıştırma Sonuçları ve Kıyaslamalı Performans Analizi Arayüz Tasarımı (Google Stitch Tasarımı).", "3.17", max_w=14.0, max_h=17.0)
    add_fig(f"{stitch_base}/rol_ve_yetki_y_netimi/screen.png", "Kullanıcı ve Rol/Yetki Yönetimi Arayüz Tasarımı (Google Stitch Tasarımı).", "3.18", max_w=14.0, max_h=17.0)

    doc.add_page_break()

    # ==================== 12. BÖLÜM IV — SİSTEM GERÇEKLEŞTİRİMİ ====================
    print("Writing BÖLÜM IV...")
    for line in report_texts.BOLUM_IV_TEXT.strip().splitlines():
        txt = line.strip()
        if not txt:
            continue
        if txt.startswith("BÖLÜM IV"):
            add_h1("BÖLÜM IV\nSİSTEM GERÇEKLEŞTİRİMİ VE MEVCUT GELİŞTİRME DURUMU")
        elif txt.startswith("SİSTEM GERÇEKLEŞTİRİMİ"):
            continue
        elif txt.startswith("4.") and any(txt.startswith(f"4.{i}.") for i in range(1, 10)):
            add_h2(txt)
        else:
            add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
            
    # Add Tablo 4.1 Development Status Matrix
    print("Adding Tablo 4.1 (Geliştirme Durumu Matrisi)...")
    status_matrix_headers = ["Bileşen / Modül", "İlgili Katman", "Geliştirme Durumu", "Teknik Doğrulama ve Sınır Notu"]
    status_matrix_data = [
        ["Depo Yönetimi (Warehouse CRUD)", "WebUI / App / Persistence", "Gerçekleştirildi", "EF Core CRUD servisleri, DTO'lar, Controller ve View'lar eksiksiz kodlanmıştır."],
        ["Depo Yerleşim Yönetimi (2D Layout)", "WebUI / App / Persistence", "Gerçekleştirildi", "18x12 interaktif ızgara editörü, tekil Depot (BR-011) ve atomik transaction kaydı tamamlandı."],
        ["Toplama Noktası Koruma (PL-05)", "Application / Persistence", "Gerçekleştirildi", "Üzerinde adres olan raf hücrelerinin silinmesi ve tip değişimi serviste kilitlenmiştir."],
        ["Ürün ve Toplama Noktası Altyapısı", "Domain / App / Persistence", "Gerçekleştirildi", "ProductService, PickingLocationService ve BFS erişilebilirlik doğrulayıcısı kodlanmıştır."],
        ["Kimlik ve Yetkilendirme (Identity)", "WebUI / App / Persistence", "Gerçekleştirildi", "5 rol, 13 izin anahtarı, [HasPermission] özniteliği ve Seed Data altyapısı hazırlandı."],
        ["Sipariş Yönetimi (Order CRUD)", "Domain / WebUI", "Tasarlandı", "Domain entity ve enum'ları mevcuttur; servis ve UI implementasyonu sonraki görevdedir."],
        ["Depo Graf Motoru (Graph Builder)", "Infrastructure", "Planlandı", "Yürünebilir hücrelerden G=(V,E) grafı çıkarma bileşeni mimaride yer almakta, kodlanacaktır."],
        ["Dijkstra En Kısa Yol ve Mesafe Matrisi", "Infrastructure", "Planlandı", "Çiftler arası en kısa yürüyüş yolu algoritması tasarlanmış, kodlama aşamasına bırakılmıştır."],
        ["Nearest Neighbor ve 2-opt Motoru", "Infrastructure", "Planlandı", "Sezgisel rota optimizasyon motorları sonraki geliştirme iterasyonunda kodlanacaktır."],
        ["Deneysel Kıyaslama ve Simülasyon", "Domain / Infrastructure", "Planlandı", "Sentetik sipariş üretimi ve toplu deney motoru analiz ve tasarımda tanımlanmıştır."],
        ["Canlı Veritabanı Bağlantısı", "Persistence / Database", "Doğrulanamadı", "Geliştirme makinesinde canlı SQL Server bağlantısı önceki kontrolde doğrulanamamıştır."]
    ]
    add_styled_table("RouteOpt Bileşenleri Geliştirme Durumu Matrisi", "4.1", status_matrix_headers, status_matrix_data, [4.0, 3.2, 3.0, 5.0])

    doc.add_page_break()

    # ==================== 13. BÖLÜM V — SONUÇ, TARTIŞMA VE ÖNERİLER ====================
    print("Writing BÖLÜM V...")
    for line in report_texts.BOLUM_V_TEXT.strip().splitlines():
        txt = line.strip()
        if not txt:
            continue
        if txt.startswith("BÖLÜM V"):
            add_h1("BÖLÜM V\nSONUÇ, TARTIŞMA VE ÖNERİLER")
        elif txt.startswith("SONUÇ, TARTIŞMA"):
            continue
        elif txt.startswith("5.") and any(txt.startswith(f"5.{i}.") for i in range(1, 10)):
            add_h2(txt)
        else:
            add_p(txt, align=WD_ALIGN_PARAGRAPH.JUSTIFY)
            
    doc.add_page_break()

    # ==================== 14. KAYNAKÇA ====================
    print("Writing KAYNAKÇA...")
    add_h1("KAYNAKÇA")
    for line in report_texts.KAYNAKCA_TEXT.strip().splitlines():
        txt = line.strip()
        if not txt or txt == "KAYNAKÇA":
            continue
        p_ref = doc.add_paragraph()
        p_ref.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p_ref.paragraph_format.line_spacing = 1.0
        p_ref.paragraph_format.space_before = Pt(3)
        p_ref.paragraph_format.space_after = Pt(6)
        # Hanging indent 1.0 cm
        p_ref.paragraph_format.left_indent = Cm(1.0)
        p_ref.paragraph_format.first_line_indent = Cm(-1.0)
        r = p_ref.add_run(txt)
        r.font.name = 'Times New Roman'
        r.font.size = Pt(11)

    # Save output file
    target_path = r"C:\Users\berkg\OneDrive\Desktop\Masaaltı\AYU YBS Uygulama Projesi\2026-2027\Proje_Rapor_Taslak_V5.docx"
    print(f"Saving final document to: {target_path}")
    doc.save(target_path)
    print("Document successfully created and saved!")
    
    # Also save a local backup copy in workspace
    local_backup = "Proje_Rapor_Taslak_V5.docx"
    doc.save(local_backup)
    print(f"Local backup saved to: {local_backup}")

if __name__ == "__main__":
    build_report()
