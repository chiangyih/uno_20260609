#include <Arduino.h>
int led=LED_BUILTIN ; // 定義內建 LED 的腳位，方便後續使用。

// 顯示序列埠等待提示：只輸出字樣，不換行，讓游標停在 input= 後方。
static void printPrompt() {
  Serial.print("input=");
}

void setup() {
  // 將 Arduino Uno 內建 LED 設為輸出模式，方便後續用序列埠控制亮滅。
  pinMode(LED_BUILTIN, OUTPUT);
  // 開機先關閉內建 LED，確保一上電就是預期狀態。
  digitalWrite(LED_BUILTIN, LOW);
  // 啟動序列埠，並與序列監控器使用相同鮑率。
  Serial.begin(9600);

  printPrompt(); // 並非內建的標準函式，而是工程師在撰寫命令列介面（CLI）或序列埠通訊（Serial Communication）時，常用來輸出「提示符號」（例如 > 或 Cmd>）以提醒使用者輸入指令的自訂函式
}

void loop() {
  // 只有在序列埠真的收到資料時才進行讀取，避免空輪詢造成不必要處理。
  if (Serial.available() > 0) {
    // 逐字元讀取使用者送進來的內容。
    char input = Serial.read();

    // 序列監控器常會附帶換行或回車字元，這些不是控制指令，直接忽略。
    if (input == '\r' || input == '\n') {
      return;
    }

    // 將使用者輸入回顯到終端，讓序列監控器可以直接看到收到的字元。
    Serial.print(input);

    // 收到 '1' 就點亮內建 LED，收到 '0' 就關閉內建 LED。
    if (input == '1') {
      digitalWrite(led, HIGH);
    } else if (input == '0') {
      digitalWrite(led, LOW);
    }

    // 換行後重新顯示等待提示，讓下一次輸入從新的行首開始。
    Serial.println();
    printPrompt();
  }
}