using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleProject_Game
{
    internal class Program
    {
        static string ComputerNumber() //컴퓨터의 숫자
        {
            int answer = 0;
            string output;
            while (true)
            {
                Console.Clear();

                Random ComputerNum = new Random();
                answer = ComputerNum.Next(102, 987);

                string textNum = answer.ToString();

                if ((textNum[0] != textNum[1]) && (textNum[1] != textNum[2]) && (textNum[0] != textNum[2]))
                {
                    output = textNum;
                    break;

                }
            }
            return output;
        }
        static string PlayerInput() //플레이어 입력 필터
        {
            int playerNum;
            string output;
            while (true)
            {
                string textNum = Console.ReadLine();

                if (int.TryParse(textNum, out playerNum) && (playerNum < 1000) && (playerNum > 102))
                {
                    if ((textNum[0] != textNum[1]) && (textNum[1] != textNum[2]) && (textNum[0] != textNum[2]))
                    {
                        output = textNum;
                        break;
                    }
                }
                Console.WriteLine("다시 입력해주세요");
            }
            return output;
        }
        static int Ball(string answer, string playerNum)    //ball 로직
        {
            int ball = 0;
            for (int i = 0; i < answer.Length; i++)
            {
                for (int j = 0; j < playerNum.Length; j++)
                {
                    if (answer[i] == playerNum[j])
                    {
                        ball++;
                    }
                }
            }
            return ball;
        }
        static int Strike(string answer , string playerNum) //strike 로직
        {
            int strike = 0;
            for (int i = 0; i < answer.Length; i++)
            {
                if (answer[i] == playerNum[i])
                {
                    strike++;
                }
            }
            return strike;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("게임 시작을 위해 아무 키나 입력하세요.");
            Console.ReadLine();
            Console.WriteLine("각 자리가 중복되지 않는 세자리 숫자를 입력하세요.");

            string answer = "";
            string playerNum = "";
            int ining = 1;
            int strike = 0;
            int ball = 0;

            answer = ComputerNumber();                  //정답    

            for (ining = 1; ining < 10; ining++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine($"{ining}회(턴)입니다.");
                Console.ResetColor();

                playerNum = PlayerInput();                  //플레이어 입력

                strike = Strike(answer, playerNum);         //스트라이크 값

                ball = Ball(answer, playerNum) - strike;    //Ball로직의 값에서 같은 자리일 때의 값을 빼야 함

                #region 정답 판정
                if (strike + ball == 0)                     
                {
                    Console.WriteLine("아웃");
                }
                else if (strike == 3)
                {
                    Console.WriteLine($"승리! 정답: {answer}");
                    break;
                }
                else
                {
                    Console.WriteLine($"{strike}스트라이크/{ball}볼");
                }
                #endregion
            }

            if (ining == 10)
            {
                Console.WriteLine($"패배! 정답: {answer}");
            }
        }
    }
}
