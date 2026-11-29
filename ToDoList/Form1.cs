// ===== 사용할 기능(라이브러리) 불러오기 =====
using System;                  // 기본 기능 (string, int 등)
using System.IO;               // 파일 읽기/쓰기 (File, Path)
using System.Runtime.InteropServices;   // 윈도우 기본 기능(DllImport) 사용 - 힌트 문구용
using System.Windows.Forms;    // 윈폼 화면 부품 (Form, Button, TextBox 등)

namespace ToDoList   // Form1.Designer.cs의 namespace와 똑같아야 함
{
    // partial: Form1 클래스가 이 파일 + Form1.Designer.cs 두 파일로 나뉘어 있다는 뜻
    //   - Form1.Designer.cs : 화면 부품(버튼, 목록 등) 배치 → 디자이너가 자동으로 써 주는 코드
    //   - Form1.cs (이 파일) : 버튼을 눌렀을 때 하는 일 → 우리가 직접 쓰는 코드
    // : Form  → Form(윈도우 창) 클래스를 상속받음
    public partial class Form1 : Form
    {
        // 할 일을 저장할 파일 경로 (실행 파일(.exe)이 있는 폴더의 todo.txt)
        private string filePath = Path.Combine(Application.StartupPath, "todo.txt");

        // ===== 힌트 문구(입력칸이 비어 있을 때 흐리게 보이는 안내 글자) =====
        // .NET Framework 4.7.2의 TextBox에는 PlaceholderText 속성이 없어서
        // 윈도우에 들어 있는 기능(EM_SETCUEBANNER 메시지)을 직접 불러서 사용함
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        // 입력칸에 힌트 문구 넣기
        // wParam을 1로 주면 입력칸을 클릭해서 커서가 있어도 (글자를 쓰기 전까지는) 힌트가 보임
        private void SetHint(TextBox textBox, string hint)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, hint);
        }

        // ===== 2. 생성자: 프로그램이 켜질 때 가장 먼저 실행 =====
        public Form1()
        {
            InitializeComponent();  // Form1.Designer.cs에서 버튼·목록 등을 만들고 배치 (지우면 안 됨)
            LoadTodos();            // 저장된 할 일 불러오기
            UpdateCount();          // 개수 표시 갱신
        }

        // ===== 3. 창이 처음 화면에 뜰 때 (폼을 더블클릭하면 생기는 메서드) =====
        private void Form1_Load(object sender, EventArgs e)
        {
            // 힌트 문구는 입력칸이 실제로 만들어진 뒤에만 넣을 수 있음
            // Load 시점에는 이미 만들어져 있으므로 여기서 넣음
            SetHint(txtTodo, "할 일을 입력하고 Enter를 누르세요");
        }

        // ===== 4. 할 일 추가 =====
        private void AddTodo()
        {
            string text = txtTodo.Text.Trim();   // 앞뒤 공백 제거

            if (text == "")                      // 아무것도 안 썼으면
            {
                MessageBox.Show("할 일을 입력하세요.");
                return;                          // 메서드 종료 (아래 코드 실행 안 함)
            }

            lstTodo.Items.Add(text);   // 목록에 추가
            txtTodo.Clear();           // 입력칸 비우기
            txtTodo.Focus();           // 바로 다음 할 일을 쓸 수 있게 커서 이동
            UpdateCount();             // 개수 다시 세기
        }

        // [추가] 버튼 클릭
        // object sender: 이벤트를 일으킨 부품(여기서는 btnAdd), EventArgs e: 이벤트 추가 정보
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddTodo();
        }

        // 입력칸에서 Enter 키를 누르면 추가
        private void TxtTodo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddTodo();
                e.SuppressKeyPress = true;   // Enter 칠 때 나는 "띵" 소리 없애기
            }
        }

        // ===== 5. [선택 지우기]: 선택한 항목 하나 삭제 =====
        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            int index = lstTodo.SelectedIndex;   // 선택된 줄 번호 (선택 안 했으면 -1)

            if (index == -1)
            {
                MessageBox.Show("지울 항목을 선택하세요.");
                return;
            }

            lstTodo.Items.RemoveAt(index);   // 해당 번호의 항목 삭제
            UpdateCount();
        }

        // ===== 6. [완료 지우기]: 체크된 항목만 모두 삭제 =====
        private void BtnDeleteDone_Click(object sender, EventArgs e)
        {
            int removed = 0;   // 몇 개 지웠는지 세기

            // 뒤에서부터 지워야 함!
            // 앞에서부터 지우면 지울 때마다 뒤 항목 번호가 한 칸씩 당겨져서 건너뛰는 항목이 생김
            for (int i = lstTodo.Items.Count - 1; i >= 0; i--)
            {
                if (lstTodo.GetItemChecked(i))   // i번째가 체크되어 있으면
                {
                    lstTodo.Items.RemoveAt(i);
                    removed++;
                }
            }

            if (removed == 0)
            {
                MessageBox.Show("완료된 항목이 없습니다.");
            }
            UpdateCount();
        }

        // ===== 7. [전체 지우기]: 화면의 목록을 모두 비우기 =====
        // 화면 목록만 비우고 저장 파일(todo.txt)은 바로 건드리지 않음
        // (창을 닫을 때 빈 목록으로 저장됨)
        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            if (lstTodo.Items.Count == 0)
            {
                MessageBox.Show("지울 항목이 없습니다.");
                return;
            }

            lstTodo.Items.Clear();   // 목록 전체 비우기
            UpdateCount();
        }

        // ===== 8. [전체 초기화]: 모든 체크 해제 =====
        private void BtnUncheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstTodo.Items.Count; i++)
            {
                lstTodo.SetItemChecked(i, false);   // i번째 체크 끄기
            }
            UpdateCount();
        }

        // ===== 9. [전체 삭제]: 목록 + 저장 파일(todo.txt)까지 삭제 =====
        private void BtnDeleteAll_Click(object sender, EventArgs e)
        {
            // 정말 지울지 한 번 더 물어보기
            DialogResult answer = MessageBox.Show(
                "모든 할 일과 저장 파일을 삭제합니다.\n되돌릴 수 없습니다. 계속할까요?",
                "전체 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)   // [아니요]를 눌렀으면 아무것도 안 함
            {
                return;
            }

            lstTodo.Items.Clear();            // 화면 목록 비우기

            if (File.Exists(filePath))        // 저장 파일이 있으면
            {
                File.Delete(filePath);        // 파일 삭제
            }

            UpdateCount();
            MessageBox.Show("전체 삭제했습니다.");
        }

        // ===== 10. 체크 상태가 바뀔 때 =====
        private void LstTodo_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // ItemCheck는 체크가 "바뀌기 직전"에 실행됨
            // 그래서 지금 바로 세면 바뀌기 전 개수가 나옴
            // BeginInvoke: 체크가 실제로 바뀐 다음에 UpdateCount를 실행하도록 잠깐 미룸

            // 창이 아직 화면에 만들어지기 전(생성자에서 LoadTodos로 불러올 때)에는
            // BeginInvoke를 쓸 수 없어서 프로그램이 꺼짐 → 그때는 그냥 넘어감
            // (생성자 마지막에 UpdateCount()를 따로 부르니까 개수는 정상 표시됨)
            if (!this.IsHandleCreated)
            {
                return;
            }

            this.BeginInvoke(new MethodInvoker(UpdateCount));
        }

        // ===== 11. 개수 표시 갱신 =====
        private void UpdateCount()
        {
            int total = lstTodo.Items.Count;   // 전체 개수
            int done = 0;                      // 완료 개수

            for (int i = 0; i < total; i++)
            {
                if (lstTodo.GetItemChecked(i))
                {
                    done++;
                }
            }

            lblCount.Text = "전체 " + total + "개 / 완료 " + done + "개 / 남음 " + (total - done) + "개";
        }

        // ===== 12. 파일에 저장 =====
        // 저장 형식: 한 줄에 하나씩 "1|할 일" (완료) 또는 "0|할 일" (미완료)
        private void SaveTodos()
        {
            string[] lines = new string[lstTodo.Items.Count];   // 항목 개수만큼 배열 만들기

            for (int i = 0; i < lstTodo.Items.Count; i++)
            {
                string state;
                if (lstTodo.GetItemChecked(i))
                {
                    state = "1";
                }
                else
                {
                    state = "0";
                }

                lines[i] = state + "|" + lstTodo.Items[i].ToString();
            }

            File.WriteAllLines(filePath, lines);   // 배열의 각 칸을 한 줄씩 파일에 쓰기
        }

        // ===== 13. 파일에서 불러오기 =====
        private void LoadTodos()
        {
            if (!File.Exists(filePath))   // 파일이 없으면 (처음 실행) 그냥 끝
            {
                return;
            }

            string[] lines = File.ReadAllLines(filePath);   // 파일 전체를 줄 단위로 읽기

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.Length < 2)   // "0|" 보다 짧은 이상한 줄은 건너뛰기
                {
                    continue;
                }

                string state = line.Substring(0, 1);   // 첫 글자: "1" 또는 "0"
                string text = line.Substring(2);       // 3번째 글자부터 끝까지: 할 일 내용

                int index = lstTodo.Items.Add(text);   // 추가하고, 추가된 번호를 받음

                if (state == "1")
                {
                    lstTodo.SetItemChecked(index, true);   // 완료였으면 체크
                }
            }
        }

        // ===== 14. 창이 닫힐 때 자동 저장 =====
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveTodos();
        }
    }
}
