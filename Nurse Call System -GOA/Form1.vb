Imports System.IO.Ports
Imports System.Data.OleDb
Imports System.Timers.Timer
Imports System.Threading.Tasks
Imports System.Threading

Public Class Form1

    Private Property objCmd As OleDbCommand
    Public portsToOpen As String()
    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show("Are you sur to close this application?", "Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

            ' Clean up resources and safely shut down all open connections
            For Each kvp In activePorts
                If kvp.Value IsNot Nothing AndAlso kvp.Value.IsOpen Then
                    RemoveHandler kvp.Value.DataReceived, AddressOf AllPorts_DataReceived
                    kvp.Value.Close()
                    kvp.Value.Dispose()
                End If
            Next
            activePorts.Clear()

            Environment.Exit(0)

        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Static loadCount As Integer = 0
        loadCount += 1

        MessageBox.Show("Form1_Load = " & loadCount)

        Button2.Image = Image.FromFile("C:\Softech\Report.png").GetThumbnailImage(25, 40, Nothing, IntPtr.Zero)
        ' time
        Timer1.Enabled = True


        RoundButton(Button1)



        PictureBox6.Image = Image.FromFile("C:\Softech\Red.png")

        Me.Invoke(New MethodInvoker(Sub()

                                        Dim dt As DataTable = GetData("SELECT TOP 1 Port, Port2, Port3 FROM Port WHERE ID = 1")

                                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

                                            portsToOpen = New String() {
        dt.Rows(0)("Port").ToString().Trim(),
        dt.Rows(0)("Port2").ToString().Trim(),
        dt.Rows(0)("Port3").ToString().Trim()
    }

                                            InitializeMultiplePorts(portsToOpen)

                                            '================ Port 1 =================
                                            If PortStatus.Length > 1 Then

                                                Dim Port1 As String() = PortStatus(1).Split(","c)

                                                ToolStripStatusLabel10.Text = "Mute " & Port1(0)

                                                If Port1.Length > 1 AndAlso Port1(1).Trim() = "1" Then
                                                    ToolStripStatusLabel10.BackColor = Color.Green
                                                    ToolStripStatusLabel10.ForeColor = Color.White
                                                Else
                                                    ToolStripStatusLabel10.BackColor = Color.Red
                                                    ToolStripStatusLabel10.ForeColor = Color.White
                                                End If

                                            End If

                                            '================ Port 2 =================
                                            If PortStatus.Length > 2 Then

                                                Dim Port2 As String() = PortStatus(2).Split(","c)

                                                ToolStripStatusLabel8.Text = Port2(0)

                                                If Port2.Length > 1 AndAlso Port2(1).Trim() = "1" Then
                                                    ToolStripStatusLabel8.BackColor = Color.Green
                                                    ToolStripStatusLabel8.ForeColor = Color.White
                                                Else
                                                    ToolStripStatusLabel8.BackColor = Color.Red
                                                    ToolStripStatusLabel8.ForeColor = Color.White
                                                End If

                                            End If

                                            '================ Port 3 =================
                                            If PortStatus.Length > 3 Then

                                                Dim Port3 As String() = PortStatus(3).Split(","c)

                                                ToolStripStatusLabel9.Text = Port3(0)

                                                If Port3.Length > 1 AndAlso Port3(1).Trim() = "1" Then
                                                    ToolStripStatusLabel9.BackColor = Color.Green
                                                    ToolStripStatusLabel9.ForeColor = Color.White
                                                Else
                                                    ToolStripStatusLabel9.BackColor = Color.Red
                                                    ToolStripStatusLabel9.ForeColor = Color.White
                                                End If

                                            End If

                                        Else

                                            MessageBox.Show("Port configuration not found.", "Error")

                                        End If

                                        '================ Header ==================
                                        Dim HR_dt As DataTable = GetData("SELECT TOP 1 WingName, StationName FROM HeaderName WHERE ID = 1")

                                        If HR_dt IsNot Nothing AndAlso HR_dt.Rows.Count > 0 Then
                                            WingName = HR_dt.Rows(0)("WingName").ToString()
                                            Station = HR_dt.Rows(0)("StationName").ToString()

                                            Label1.Text = WingName
                                            Label2.Text = Station
                                        End If

                                        '================ Total Rooms ==================
                                        Dim Total_dt As DataTable = GetData("SELECT COUNT(OrderNo) AS Total FROM RoomDetails")

                                        If Total_dt IsNot Nothing AndAlso Total_dt.Rows.Count > 0 Then
                                            total_lb = Convert.ToInt32(Total_dt.Rows(0)("Total"))
                                        End If

                                        '================ Room Labels ==================
                                        lb_arr = {
    Label9, Label10, Label11, Label12, Label13, Label14,
    Label15, Label16, Label17, Label18, Label19, Label20,
    Label21, Label22, Label23, Label24, Label25, Label26,
    Label27, Label28, Label29, Label30, Label31, Label32,
    Label33, Label34, Label35, Label36, Label37, Label38,
    Label39, Label40, Label41, Label42, Label43, Label44,
    Label45, Label46, Label47, Label48, Label49, Label50,
    Label51, Label52, Label53, Label54, Label55, Label56,
    Label57, Label58, Label59, Label60
}

                                        '================ Label Size ==================
                                        Dim lb_dt As DataTable = GetData("SELECT TOP 1 Width, Height, FontSize FROM LabelSizeSet WHERE ID = 1")

                                        If lb_dt IsNot Nothing AndAlso lb_dt.Rows.Count > 0 Then
                                            lbWidth = Convert.ToInt32(lb_dt.Rows(0)("Width"))
                                            lbHeight = Convert.ToInt32(lb_dt.Rows(0)("Height"))
                                            FontSize = Convert.ToSingle(lb_dt.Rows(0)("FontSize"))
                                        End If

                                        '================ Load Rooms ==================
                                        For i As Integer = 0 To lb_arr.Length - 1

                                            If i < total_lb Then

                                                Dim tb_room As DataTable =
            GetData("SELECT * FROM RoomDetails WHERE OrderNo=" & (i + 1))

                                                If tb_room IsNot Nothing AndAlso tb_room.Rows.Count > 0 Then

                                                    lb_arr(i).Text = tb_room.Rows(0)("RoomNo").ToString()

                                                    arrLP(i, 0) = tb_room.Rows(0)("RoomNo").ToString()
                                                    arrLP(i, 4) = tb_room.Rows(0)("OrderNo").ToString()

                                                End If

                                                lb_arr(i).Size = New Size(lbWidth, lbHeight)
                                                lb_arr(i).Font = New Font("DS-Digital", FontSize, FontStyle.Bold)
                                                lb_arr(i).Visible = True

                                            Else

                                                lb_arr(i).Visible = False

                                            End If

                                        Next

                                        '================ Total Controller ==================
                                        Dim Total_Cont As DataTable = GetData("SELECT TOP 1 Total FROM Total_Controllor")

                                        If Total_Cont IsNot Nothing AndAlso Total_Cont.Rows.Count > 0 Then
                                            Total_Controllor = Total_Cont.Rows(0)("Total").ToString()
                                        End If

                                        '================ Mute Controller ==================
                                        Dim Mute_Cont As DataTable = GetData("SELECT TOP 1 ID FROM Mute_Controllor")

                                        If Mute_Cont IsNot Nothing AndAlso Mute_Cont.Rows.Count > 0 Then
                                            Mute_Controllor = Mute_Cont.Rows(0)("ID").ToString()
                                        End If

                                        '================ Mute Time ==================
                                        Dim Mute_Time As DataTable = GetData("SELECT TOP 1 TimeInSec FROM MuteTime")

                                        If Mute_Time IsNot Nothing AndAlso Mute_Time.Rows.Count > 0 Then

                                            MuteTimeInSec = Convert.ToInt32(Mute_Time.Rows(0)("TimeInSec"))

                                            Timer7.Interval = MuteTimeInSec * 1000

                                        End If


                                        'data send for mute
                                        Timer2.Enabled = True
                                        Timer2.Interval = 100
                                        'blinking arr check 
                                        Timer3.Enabled = True
                                        Timer3.Interval = 1000
                                        'Voice arr check 
                                        Timer4.Enabled = True
                                        Timer4.Interval = 1000

                                    End Sub))




    End Sub

    Private Sub Timer1_Tick(sender As Object, e As System.EventArgs) Handles Timer1.Tick
        Label6.Text = System.DateTime.Now.ToString("dd/MM/yyyy")
        Label7.Text = System.DateTime.Now.ToString("HH:mm:ss tt")
    End Sub

    Public Sub InitializeMultiplePorts(portNames As String())
        Static count As Integer = 0
        count += 1

        MessageBox.Show("InitializeMultiplePorts Call No = " & count)
        MessageBox.Show("InitializeMultiplePorts Called")
        Dim x As Integer = 1

        For Each portName As String In portNames

            portName = portName.Trim()

            If portName = "" Then
                PortStatus(x) = "Not Configured,0"
                x += 1
                Continue For
            End If

            If Not My.Computer.Ports.SerialPortNames.Contains(portName) Then
                PortStatus(x) = portName & " does not exist,0"
                x += 1
                Continue For
            End If

            Try

                Dim sp As New SerialPort(portName, 9600, Parity.None, 8, StopBits.One)

                AddHandler sp.DataReceived, AddressOf AllPorts_DataReceived

                sp.Open()

                MessageBox.Show(portName & " Open = " & sp.IsOpen.ToString())

                activePorts.Add(portName, sp)

                PortStatus(x) = portName & " Connected,1"

                'Catch ex As Exception

                '    'PortStatus(x) = portName & " : " & ex.Message & ",0"

                'End Try
            Catch ex As Exception

                MessageBox.Show(
                    "Port = " & portName & vbCrLf &
                    "Error = " & ex.ToString()
                )

                PortStatus(x) = portName & " : " & ex.Message & ",0"

            End Try

            x += 1

        Next

    End Sub
    Public Sub AllPorts_DataReceived(sender As Object, e As SerialDataReceivedEventArgs)
        ' 1. Identify WHICH port sent the data by casting the sender
        Dim standardPort As SerialPort = CType(sender, SerialPort)
        Dim incomingPortName As String = standardPort.PortName

        Do While standardPort.BytesToRead > 0
            buff_rx = standardPort.ReadByte
            Dim x As String = Convert.ToChar(buff_rx).ToString()
            Try
                Me.Invoke(Sub()

                              If x = Chr(13) Then

                                  UpdateUiLog(incomingPortName, DataByteStore)

                                  DataRecString = DataByteStore


                                  DataByteStore = ""
                                  Dim strlen As Integer = DataRecString.Length
                                  Dim mID As String = DataRecString.Substring(1, 2)
                                  If DataRecString.Substring(0, 1) = "$" Then
                                      If strArray(mID) <> DataRecString Then
                                          strArray(mID) = DataRecString

                                          If DataRecString.Length = 6 Then
                                              If CInt(Mute_Controllor) = CInt(mID) Then
                                                  If DataRecString.Substring(5, 1) = 1 Then
                                                      RoundButton(Button1)
                                                      Button1.BackColor = Color.Red
                                                      Button1.Text = "Mute On"
                                                      AxWindowsMediaPlayer1.settings.mute = True
                                                      Timer7.Enabled = True
                                                  End If
                                              End If

                                          ElseIf DataRecString.Length = 8 Then

                                              Dim mcuId As String = DataRecString.Substring(1, 2)

                                              '---------------- Position 1 ----------------
                                              Dim table1 As DataTable = GetData("SELECT * FROM RoomDetails WHERE Mcuid='" & mcuId & "' AND Position=1")

                                              If table1.Rows.Count > 0 Then
                                                  RD(CInt(table1.Rows(0)("OrderNo")) - 1) = table1.Rows(0)("R_Diff").ToString()
                                                  arrLP(CInt(table1.Rows(0)("OrderNo")) - 1, 1) = CInt(DataRecString.Substring(5, 1))

                                                  CreateAndInsert(table1.Rows(0)("RoomNo").ToString(), DataRecString.Substring(5, 1))
                                              End If

                                              '---------------- Position 2 ----------------
                                              Dim table2 As DataTable = GetData("SELECT * FROM RoomDetails WHERE Mcuid='" & mcuId & "' AND Position=2")

                                              If table2.Rows.Count > 0 Then
                                                  RD(CInt(table2.Rows(0)("OrderNo")) - 1) = table2.Rows(0)("R_Diff").ToString()
                                                  arrLP(CInt(table2.Rows(0)("OrderNo")) - 1, 1) = CInt(DataRecString.Substring(6, 1))

                                                  CreateAndInsert(table2.Rows(0)("RoomNo").ToString(), DataRecString.Substring(6, 1))
                                              End If

                                              '---------------- Position 3 ----------------
                                              Dim table3 As DataTable = GetData("SELECT * FROM RoomDetails WHERE Mcuid='" & mcuId & "' AND Position=3")

                                              If table3.Rows.Count > 0 Then
                                                  RD(CInt(table3.Rows(0)("OrderNo")) - 1) = table3.Rows(0)("R_Diff").ToString()
                                                  arrLP(CInt(table3.Rows(0)("OrderNo")) - 1, 1) = CInt(DataRecString.Substring(7, 1))

                                                  CreateAndInsert(table3.Rows(0)("RoomNo").ToString(), DataRecString.Substring(7, 1))
                                              End If

                                          End If
                                      End If
                                  End If


                              Else
                                  DataByteStore = DataByteStore + x.Trim
                              End If
                          End Sub)

            Catch ex As Exception
            End Try

        Loop



    End Sub
    Public Sub update_data(portName As String, ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub UpdateUiLog(portName As String, data As String)
        ' Example UI Action: Direct data processing based on its origin port

        Select Case portName

            Case portsToOpen(0)
                ToolStripStatusLabel4.Text = data
            Case portsToOpen(1)
                ToolStripStatusLabel5.Text = data
            Case portsToOpen(2)
                ToolStripStatusLabel6.Text = data
        End Select


    End Sub

    Public Function CreateAndInsert(ByVal Room As String, ByVal P As String)

        Dim tableName As String
        tableName = "History" & Room
        If DoesTableExist(tableName) = True Then    'exists
            MyNonQuery("INSERT INTO `" & tableName & "`(`Status`) VALUES ('" & P & "')")
        Else    'not exists
            Dim SQL As String
            SQL = "CREATE TABLE `" & tableName & "` (`Status` MEMO, `DateTime1` DATETIME DEFAULT NOW());"
            Application.DoEvents()
            conn.Open()
            objCmd = New OleDbCommand(SQL, conn)
            objCmd.ExecuteNonQuery()
            conn.Close()    'MsgBox("Table has been created")
        End If

        Return Nothing
    End Function

    Private Sub MultiPortForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Clean up resources and safely shut down all open connections
        For Each kvp In activePorts
            If kvp.Value IsNot Nothing AndAlso kvp.Value.IsOpen Then
                RemoveHandler kvp.Value.DataReceived, AddressOf AllPorts_DataReceived
                kvp.Value.Close()
                kvp.Value.Dispose()
            End If
        Next
        activePorts.Clear()
    End Sub


    Private Sub Timer2_Tick(sender As Object, e As System.EventArgs) Handles Timer2.Tick

        On Error GoTo exit1

        dealy_sd += 1

        If dealy_sd >= 3 Then

            dealy_sd = 0

            If counter_sd < Convert.ToInt32(Total_Controllor) Then
                counter_sd += 1
            Else
                counter_sd = 1
            End If

            Dim command_send As String

            If counter_sd < 10 Then
                command_send = "$0" & counter_sd.ToString() & "IN?"
            Else
                command_send = "$" & counter_sd.ToString() & "IN?"
            End If

            ToolStripStatusLabel2.Text = command_send

            For Each sp As SerialPort In activePorts.Values

                If sp IsNot Nothing AndAlso sp.IsOpen Then
                    sp.Write(command_send & vbCr)
                End If

            Next

        End If

exit1:

    End Sub



    Private Sub Timer3_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer3.Tick

        On Error Resume Next

        showText1 = Not showText1

        Dim calltype As String
        Dim rno As String

        For i As Integer = 0 To total_lb - 1

            'Check array index
            If i > arrLP.GetUpperBound(0) Then Exit For

            'Room No
            If arrLP(i, 0) IsNot Nothing Then
                rno = arrLP(i, 0).ToString()
            Else
                rno = ""
            End If

            'Call Type
            If arrLP(i, 1) IsNot Nothing Then
                calltype = arrLP(i, 1).ToString()
            Else
                calltype = "0"
            End If

            If calltype = "1" Then

                If showText1 Then
                    lb_arr(i).Text = rno
                    lb_arr(i).ForeColor = Color.Green
                    lb_arr(i).BackColor = Color.LightSkyBlue
                Else
                    lb_arr(i).Text = ""
                    lb_arr(i).ForeColor = Color.White
                    lb_arr(i).BackColor = Color.Green
                End If

            Else

                lb_arr(i).Text = rno
                lb_arr(i).ForeColor = Color.Black
                lb_arr(i).BackColor = Color.LightSkyBlue

            End If

        Next

    End Sub
    Private Sub Timer4_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer4.Tick
        Dim calltype1 As String
        Dim calltype2 As String
        Dim calltype3 As String
        Dim calltype4 As String

        Dim rno As String
        calltype1 = 0
        calltype2 = 0
        calltype3 = 0
        calltype4 = 0

        On Error Resume Next
        Timer4.Enabled = False
        For i = 0 To total_lb
            rno = arrLP(i, 0)



            If arrLP(i, 1) = 1 Then
                calltype1 = arrLP(i, 1)
            End If

        Next i



        If calltype1 = 1 Then
            For i = 0 To total_lb
                rno = arrLP(i, 0)
                If arrLP(i, 1) = 1 Then

                    Dim rdiff As String = RD(i)


                    If RD(i) = "GR" Then
                        Dim song As WMPLib.IWMPMedia
                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\call.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Enabled = True
                        Timer5.Interval = 1000
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\gen.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Interval = 1200
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        Dim temp_str As String
                        Dim j As Integer
                        temp_str = arrLP(i, 0)
                        j = temp_str.Length
                        For j = 1 To temp_str.Length
                            Dim t As String
                            t = Mid(temp_str, j, 1)
                            AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\" & Mid(temp_str, j, 1) & ".mp3"
                            AxWindowsMediaPlayer1.Ctlcontrols.play()
                            AxWindowsMediaPlayer1.settings.volume = 200
                            Timer5.Interval = 800
                            flag = 1
                            While flag = 1
                                Application.DoEvents()
                            End While
                        Next j

                    ElseIf RD(i) = "SPR" Then

                        Dim song As WMPLib.IWMPMedia
                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\call.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Enabled = True
                        Timer5.Interval = 1000
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\spr.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Interval = 1800
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        Dim temp_str As String
                        Dim j As Integer
                        temp_str = arrLP(i, 0)
                        j = temp_str.Length
                        For j = 1 To temp_str.Length
                            Dim t As String
                            t = Mid(temp_str, j, 1)
                            AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\" & Mid(temp_str, j, 1) & ".mp3"
                            AxWindowsMediaPlayer1.Ctlcontrols.play()
                            AxWindowsMediaPlayer1.settings.volume = 200
                            Timer5.Interval = 800
                            flag = 1
                            While flag = 1
                                Application.DoEvents()
                            End While
                        Next j

                    ElseIf RD(i) = "PR" Then

                        Dim song As WMPLib.IWMPMedia
                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\call.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Enabled = True
                        Timer5.Interval = 1000
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\pr.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Interval = 1200
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        Dim temp_str As String
                        Dim j As Integer
                        temp_str = arrLP(i, 0)
                        j = temp_str.Length
                        For j = 1 To temp_str.Length
                            Dim t As String
                            t = Mid(temp_str, j, 1)
                            AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\" & Mid(temp_str, j, 1) & ".mp3"
                            AxWindowsMediaPlayer1.Ctlcontrols.play()
                            AxWindowsMediaPlayer1.settings.volume = 200
                            Timer5.Interval = 800
                            flag = 1
                            While flag = 1
                                Application.DoEvents()
                            End While
                        Next j

                    Else

                        Dim song As WMPLib.IWMPMedia
                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\call.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Enabled = True
                        Timer5.Interval = 1000
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\gen.mp3"
                        AxWindowsMediaPlayer1.Ctlcontrols.play()
                        AxWindowsMediaPlayer1.settings.volume = 200
                        Timer5.Interval = 1200
                        flag = 1
                        While flag = 1
                            Application.DoEvents()
                        End While

                        Dim temp_str As String
                        Dim j As Integer
                        temp_str = arrLP(i, 0)
                        j = temp_str.Length
                        For j = 1 To temp_str.Length
                            Dim t As String
                            t = Mid(temp_str, j, 1)
                            AxWindowsMediaPlayer1.URL = "C:\Softech\Voice\" & Mid(temp_str, j, 1) & ".mp3"
                            AxWindowsMediaPlayer1.Ctlcontrols.play()
                            AxWindowsMediaPlayer1.settings.volume = 200
                            Timer5.Interval = 800
                            flag = 1
                            While flag = 1
                                Application.DoEvents()
                            End While
                        Next j


                    End If



                End If
            Next i

        End If

        Timer4.Enabled = True

    End Sub

    Private Sub Timer5_Tick(sender As Object, e As System.EventArgs) Handles Timer5.Tick
        flag = 0
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        'Report.Show()
    End Sub


    
    
    Private Sub Form1_Shown(sender As Object, e As System.EventArgs) Handles Me.Shown
        
    End Sub

   
    
    Private Sub Timer7_Tick(sender As Object, e As System.EventArgs) Handles Timer7.Tick
        RoundButton(Button1)
        Button1.BackColor = Color.DarkGreen
        Button1.Text = "Mute Off"
        AxWindowsMediaPlayer1.settings.mute = False
        Timer7.Enabled = False
    End Sub

    Private Sub ToolStripStatusLabel10_Click(sender As Object, e As EventArgs)

    End Sub
End Class
