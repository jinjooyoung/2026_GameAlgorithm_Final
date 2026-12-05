using System.Collections.Generic;
using System.Text;

// [11단계] 검증 결과 모음 (순수 C#). 검증 스레드가 쓰고 메인 스레드(HUD)가 읽으므로 lock으로 보호.
// [Update] 화면에는 섹션별 한 줄 요약(통과 횟수)만 표시하고, 테스트별 상세 수치는 콘솔 로그용으로 따로 모은다.
public class TestReport
{
    class SectionInfo { public string title; public int pass, total; public List<string> fails = new List<string>(); }

    readonly List<SectionInfo> sections = new List<SectionInfo>();
    readonly List<string> footer = new List<string>();
    readonly StringBuilder detail = new StringBuilder(4096);
    readonly object gate = new object();
    string header = "";
    public int Passed { get; private set; }
    public int Failed { get; private set; }
    public int Version { get; private set; } // 내용이 바뀔 때마다 증가 → HUD가 바뀐 때만 다시 그림

    // 섹션 제목 = "알고리즘 — 테스트 목적"
    public void Section(string title)
    {
        lock (gate) { sections.Add(new SectionInfo { title = title }); detail.Append("\n[").Append(title).Append("]\n"); Version++; }
    }

    // 화면 하단(섹션 요약 아래)에 표시되는 한 줄
    public void Info(string text) { lock (gate) { footer.Add(text); Version++; } }

    // 콘솔 로그에만 남는 상세 수치
    public void Log(string text) { lock (gate) detail.Append("  ").Append(text).Append('\n'); }

    public void SetHeader(string text) { lock (gate) { header = text; Version++; } }

    public void Check(string name, bool ok, string info = "")
    {
        lock (gate)
        {
            if (ok) Passed++; else Failed++;
            if (sections.Count == 0) sections.Add(new SectionInfo { title = "기타" });
            SectionInfo s = sections[sections.Count - 1];
            s.total++;
            if (ok) s.pass++; else s.fails.Add(name);
            detail.Append(ok ? "  PASS  " : "  FAIL  ").Append(name).Append(info.Length > 0 ? "  —  " + info : "").Append('\n');
            Version++;
        }
    }

    public string ToRichText()
    {
        lock (gate)
        {
            StringBuilder sb = new StringBuilder(2048);
            if (header.Length > 0) sb.Append("<b>").Append(header).Append("</b>\n\n");
            foreach (SectionInfo s in sections)
            {
                bool ok = s.fails.Count == 0;
                sb.Append(ok ? "<color=#7CFC7C>[통과]</color> " : "<color=#FF6B6B>[실패]</color> ")
                  .Append(s.title).Append(" : ").Append(s.total).Append("회 중 ").Append(s.pass).Append("회 통과\n");
                foreach (string f in s.fails) sb.Append("      <color=#FF6B6B>- 실패 : ").Append(f).Append("</color>\n");
            }
            if (footer.Count > 0) sb.Append('\n');
            foreach (string l in footer) sb.Append(l).Append('\n');
            return sb.ToString();
        }
    }

    public string DetailText() { lock (gate) return detail.ToString(); }
}
