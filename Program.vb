Imports System.Data
Imports Microsoft.Data.SqlClient
Imports System.Threading
Imports System.Threading.Tasks

Module Program

    Const MyConnectionString As String = "Server=192.168.0.242,5139;Database=SPAPT_흑석자이241125;User ID=sa;Password=dycis0655)^%%;TrustServerCertificate=True;"

    Sub Main()
        Console.WriteLine("3명의 사용자가 동시 예약 시도...")
        Console.WriteLine("3초 후 테스트 시작...")
        Thread.Sleep(3000)
        Console.WriteLine("시작!")

        ' 테스트할 사용자 목록 (제공한 3개의 EXEC 구문 기준)
        Dim testCases As New List(Of (userNo As String, agentUserNo As String))
        testCases.Add(("24050001", "24050001"))
        testCases.Add(("24051056", "24050001"))
        testCases.Add(("24051061", "24050001"))

        ' 실행할 Task들을 담을 리스트
        Dim tasks As New List(Of Task)

        For Each testCase In testCases
            ' 각 사용자에 대해 별도의 Task를 생성하여 리스트에 추가
            tasks.Add(Task.Run(Sub()
                                   ' (주의) testCase 변수를 루프 안에서 복사해서 사용해야
                                   ' 스레드에서 올바른 값을 참조합니다.
                                   Dim currentUserNo = testCase.userNo
                                   Dim currentAgentNo = testCase.agentUserNo

                                   Call ExecuteReservation(currentUserNo, currentAgentNo)
                               End Sub))
        Next

        ' 모든 Task가 끝날 때까지 대기
        Task.WhenAll(tasks).Wait()

        Console.WriteLine("====================================")
        Console.WriteLine("테스트 완료.....")
        Console.WriteLine("DB 테이블 확인할 것!!!")
        Console.ReadLine()
    End Sub
    ''' 실제 예약 프로시저를 실행하는 함수
    Private Sub ExecuteReservation(ByVal userNo As String, ByVal agentUserNo As String)
        Using conn As New SqlConnection(MyConnectionString)
            Using cmd As New SqlCommand("SP_AB_TM_RSVN_SAVE_TIME", conn)
                Try
                    cmd.CommandType = CommandType.StoredProcedure

                    ' 파라미터 설정 (제공한 EXEC 구문 기준)
                    cmd.Parameters.AddWithValue("@IN_STR_NO", "21240001")
                    cmd.Parameters.AddWithValue("@IN_USR_NO", userNo)
                    cmd.Parameters.AddWithValue("@IN_AB_TKT_NO", 0)
                    cmd.Parameters.AddWithValue("@IN_AB_NO", 1) ' 1번 타석
                    cmd.Parameters.AddWithValue("@IN_ST_DTM", "202511031200")
                    cmd.Parameters.AddWithValue("@IN_ED_DTM", "202511031300")
                    cmd.Parameters.AddWithValue("@IN_RB_GB", "2") ' 상품
                    cmd.Parameters.AddWithValue("@IN_PRODUCT_SPNO", "24050012")
                    cmd.Parameters.AddWithValue("@IN_AGENT_USR_NO", agentUserNo)

                    conn.Open()

                    ' 프로시저 실행 및 결과 읽기
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Console.WriteLine($"[사용자: {userNo}] 결과: {reader("RLT_CD")} / 메시지: {reader("RLT_MSG")}")
                        End If
                    End Using

                Catch ex As Exception
                    ' 잠금 충돌이나 기타 오류 발생 시
                    Console.WriteLine($"[사용자: {userNo}] !!! 오류 발생 !!! : {ex.Message}")
                End Try
            End Using
        End Using
    End Sub

End Module