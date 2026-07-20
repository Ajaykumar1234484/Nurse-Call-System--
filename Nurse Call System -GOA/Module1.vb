Imports System.IO.Ports
Imports System.Data.OleDb

Module Module1

    Public conn As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Softech\SoftechDatabase.accdb" & ";Persist Security Info=True")
    Public showText1 As Boolean = True
    Public buff_rx As Byte
    Public buff_rx2 As Byte
    Public buff_rx3 As Byte
    Public DataRecString As String
    Public DataRecString2 As String
    Public DataRecString3 As String
    Public DataByteStore As String
    Public DataByteStore2 As String
    Public DataByteStore3 As String
    Public Total_Controllor As String
    Public Mute_Controllor As String
    Public Port1 As String
    Public datarec As String
    Public objCmd As OleDbCommand

    Public picdealy As Integer
    Public piccounter As Integer

    Public WingName As String
    Public Station As String
    Public total_lb As Integer
    Public lb_arr(52) As Label
    Public arrLP(52, 4) As String
    Public RD(52) As String
    Public strArray(52) As String

    Public lbWidth As String
    Public lbHeight As String
    Public FontSize As Integer
    Public MuteTimeInSec As String
    Public MuteFlag As Integer

    Public Mcuid As String
    Public Position As String
    Public RoomNo As String
    Public OrderNo As Integer

    Public Mcuid2 As String
    Public Position2 As String
    Public RoomNo2 As String
    Public OrderNo2 As Integer

    Public Mcuid3 As String
    Public Position3 As String
    Public RoomNo3 As String
    Public OrderNo3 As Integer

    Public Mcuid4 As String
    Public Position4 As String
    Public RoomNo4 As String
    Public OrderNo4 As Integer

    Public Position5 As String
    Public Position6 As String

    Public flag As Integer
    Public dealy_sd As Integer
    Public counter_sd As Integer

    Public dealy_rd As Integer

    ' Dictionary to manage multiple serial ports cleanly
    Public activePorts As New Dictionary(Of String, SerialPort)()
    Public PortStatus(3) As String




    'create new DataTable object to hold results
    Public Function GetData(ByVal query As String) As DataTable
        Try
            Dim cmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(query)
            Using sda As OleDb.OleDbDataAdapter = New OleDb.OleDbDataAdapter()
                cmd.Connection = conn
                sda.SelectCommand = cmd
                Using dt As DataTable = New DataTable()
                    sda.Fill(dt)
                    Return dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error in GetData: " & ex.Message)
            Return New DataTable()
        End Try
    End Function


    'insert function
    Public Sub MyNonQuery(ByVal SQCommand As String)
        Try
            Dim SQLCMD As New OleDbCommand(SQCommand, conn)
            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If
            SQLCMD.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MsgBox("Error in MyNonQuery: " & ex.Message)
        End Try
    End Sub


    Public Function DoesTableExist(ByVal tblName As String) As Boolean
        Try
            Application.DoEvents()
            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If
            Dim restrictions(3) As String
            restrictions(2) = tblName
            Dim dbTbl As DataTable = conn.GetSchema("Tables", restrictions)

            If dbTbl.Rows.Count = 0 Then
                'Table does not exist
                DoesTableExist = False
            Else
                'Table exists
                DoesTableExist = True
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox("Error in DoesTableExist: " & ex.Message)
            DoesTableExist = False
        End Try
    End Function

    Public Sub RoundButton(ByVal btn As Button)

        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.DarkGreen
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Century Gothic", 16, FontStyle.Bold)
        btn.Text = "Mute Off"

        Dim Raduis As New Drawing2D.GraphicsPath

        Raduis.StartFigure()
        'appends an elliptical arc to the current figure
        'left corner top
        Raduis.AddArc(New Rectangle(0, 0, 20, 20), 180, 90)
        'appends a line segment to the current figure
        Raduis.AddLine(10, 0, btn.Width - 20, 0)
        'appends an elliptical arc to the current figure
        'right corner top
        Raduis.AddArc(New Rectangle(btn.Width - 20, 0, 20, 20), -90, 90)
        'appends a line segment to the current figure
        Raduis.AddLine(Form1.Button1.Width, 20, btn.Width, btn.Height - 10)
        'appends an elliptical arc to the current figure 
        'right corner buttom
        Raduis.AddArc(New Rectangle(btn.Width - 25, btn.Height - 25, 25, 25), 0, 90)
        'appends a line segment to the current figure
        'left corner bottom
        Raduis.AddLine(btn.Width - 10, btn.Width, 20, btn.Height)
        'appends an elliptical arc to the current figure
        Raduis.AddArc(New Rectangle(0, btn.Height - 20, 20, 20), 90, 90)
        'Close the current figure and start a new one.
        Raduis.CloseFigure()
        'set the window associated with the control
        btn.Region = New Region(Raduis)
    End Sub

    Public Sub PortConnect()
        Try
            ' Initialize or open serial port connection if needed
            ' This is a placeholder for port connection logic
        Catch ex As Exception
            MsgBox("Error in PortConnect: " & ex.Message)
        End Try
    End Sub

End Module
