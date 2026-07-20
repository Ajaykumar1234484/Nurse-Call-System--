Imports System.Data.Odbc
Imports System.Data.OleDb
Imports System.IO
Imports Microsoft.Reporting.WinForms
Imports System.Drawing
Public Class Report
    Dim starttime As String = ""
    Dim starttime_CB As String = ""
    Dim starttime_EM As String = ""
    Dim Endtime As String = ""
    Dim Endtime_CB As String = ""
    Dim Endtime_EM As String = ""
    Dim CallTypeUsingDB As String
    Dim count As Integer
    Public Room(20) As String
    Private Sub Report_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        conn.Open()
        Dim query = "SELECT ID, RoomNo FROM RoomDetails order by ID"
        ComboBox1.Items.Add("All")
       
        Dim cmd2 As New OleDb.OleDbCommand(query, conn)
        Dim rd2 As OleDb.OleDbDataReader
        rd2 = cmd2.ExecuteReader
        While rd2.Read
            Room(rd2("ID")) = rd2("RoomNo")
            ComboBox1.Items.Add(rd2("RoomNo"))
            
        End While
        rd2.Close()
        conn.Close()

        If ComboBox1.Items.Count > 0 Then
            ComboBox1.SelectedIndex = 0    ' The first item has index 0 '
        End If

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim fromdt As String = DateTimePicker1.Value.ToString("yyyy-MM-dd")
        Dim todt As String = DateTimePicker2.Value.ToString("yyyy-MM-dd")
        Dim items As String = ComboBox1.SelectedItem.ToString
        If items = "All" Then
            Application.DoEvents()
            conn.Open()
            Dim dt As New DataTable
            dt.Columns.Add("SerialNo", GetType(String))
            dt.Columns.Add("RoomNo", GetType(String))
            dt.Columns.Add("CallType", GetType(String))
            dt.Columns.Add("CallTime", GetType(String))
            dt.Columns.Add("AckTime", GetType(String))
            dt.Columns.Add("DiffMin", GetType(String))

            count = 1
            For i = 1 To Room.Length - 1
                Dim dd As String = Room(i)
                If Room(i) <> Nothing Then

                    Dim query As String = "Select iif(Status='1','1') As CallTime, iif(Status='2','2') As EM_CallTime, iif(Status='3','3') As CB_CallTime, iif(Status='0', '0') as AckTime, DateTime1 as DiffMin from [History" & Room(i) & "] WHERE DateTime1 BETWEEN #" & fromdt & " 00:00:00# AND #" & todt & " 23:59:59#"

                    Dim cmd As New OleDb.OleDbCommand(query, conn)
                    Dim rd As OleDb.OleDbDataReader

                    Try
                        rd = cmd.ExecuteReader

                        count = 1
                        While rd.Read

                            If rd("CallTime").ToString = "1" Then
                                starttime = rd("DiffMin").ToString


                                Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & Room(i) & "' and `CallType`= '" & rd("CallTime").ToString & "'")
                                If CheckCallType.Rows.Count() > 0 Then
                                    CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                                Else
                                    CallTypeUsingDB = "Normal Call"
                                End If

                            End If
                            If rd("EM_CallTime").ToString = "2" Then
                                starttime_EM = rd("DiffMin").ToString

                                Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & Room(i) & "' and `CallType`= '" & rd("EM_CallTime").ToString & "'")
                                If CheckCallType.Rows.Count() > 0 Then
                                    CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                                Else
                                    CallTypeUsingDB = "Extra Help"
                                End If

                            End If
                            If rd("CB_CallTime").ToString = "3" Then
                                starttime_CB = rd("DiffMin").ToString

                                Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & Room(i) & "' and `CallType`= '" & rd("CB_CallTime").ToString & "'")
                                If CheckCallType.Rows.Count() > 0 Then
                                    CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                                Else
                                    CallTypeUsingDB = "Code Blue"
                                End If

                            End If
                            If rd("CB_CallTime").ToString = "4" Then
                                starttime_CB = rd("DiffMin").ToString

                                Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & Room(i) & "' and `CallType`= '" & rd("CB_CallTime").ToString & "'")
                                If CheckCallType.Rows.Count() > 0 Then
                                    CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                                Else
                                    CallTypeUsingDB = "Wash Room"
                                End If

                            End If

                            If rd("AckTime").ToString = "0" Then
                                Endtime = rd("DiffMin").ToString
                                Endtime_CB = rd("DiffMin").ToString
                                Endtime_EM = rd("DiffMin").ToString
                                If starttime <> "" Then
                                    Dim ST As DateTime = Convert.ToDateTime(starttime)
                                    Dim ET As DateTime = Convert.ToDateTime(Endtime)
                                    Dim TimeDiff As System.TimeSpan = ET - ST

                                    dt.Rows.Add(count, Room(i), CallTypeUsingDB, starttime.ToString, Endtime.ToString, TimeDiff)
                                    starttime = ""
                                    Endtime = ""
                                    count = count + 1
                                End If

                                
                            End If

                        End While

                        rd.Close()
                    Catch ex As Exception
                        'MsgBox(ex.Message)
                    End Try

                End If
            Next

            Dim x As String = dt.Rows.Count
            If dt.Rows.Count = 0 Then
                dt.Rows.Add("Data is not available")
            End If
            'DataGridView1.DataSource = dt
            Dim datasource As New ReportDataSource("DataSet1", dt)
            Me.ReportViewer1.LocalReport.DataSources.Clear()
            Me.ReportViewer1.ZoomPercent = 100%
            Me.ReportViewer1.LocalReport.DataSources.Add(datasource)
            Me.ReportViewer1.RefreshReport()

            conn.Close()
        Else


            Application.DoEvents()
            conn.Open()
            Dim dt As New DataTable
            dt.Columns.Add("SerialNo", GetType(String))
            dt.Columns.Add("RoomNo", GetType(String))
            dt.Columns.Add("CallType", GetType(String))
            dt.Columns.Add("CallTime", GetType(String))
            dt.Columns.Add("AckTime", GetType(String))
            dt.Columns.Add("DiffMin", GetType(String))
            count = 1
            'Dim query As String = "Select iif(Status='1','1') As CallTime, iif(Status='0', '0') as AckTime, DateTime1 as DiffMin from History" & items & " WHERE DateTime1 BETWEEN '" & fromdt & " 00:00:00' AND '" & todt & " 23:59:59' ORDER BY `DateTime1` DESC"
            Dim query As String = "Select iif(Status='1','1') As CallTime, iif(Status='2','2') As EM_CallTime, iif(Status='3','3') As CB_CallTime, iif(Status='0', '0') as AckTime, DateTime1 as DiffMin from [History" & items & "] WHERE DateTime1 BETWEEN #" & fromdt & " 00:00:00# AND #" & todt & " 23:59:59#"

            Dim cmd As New OleDb.OleDbCommand(query, conn)
            Dim rd As OleDb.OleDbDataReader

            Try
                rd = cmd.ExecuteReader

                count = 1
                While rd.Read

                    If rd("CallTime").ToString = "1" Then
                        starttime = rd("DiffMin").ToString


                        Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & items & "' and `CallType`= '" & rd("CallTime").ToString & "'")
                        If CheckCallType.Rows.Count() > 0 Then
                            CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                        Else
                            CallTypeUsingDB = "Normal Call"
                        End If

                    End If
                    If rd("EM_CallTime").ToString = "2" Then
                        starttime_EM = rd("DiffMin").ToString

                        Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & items & "' and `CallType`= '" & rd("EM_CallTime").ToString & "'")
                        If CheckCallType.Rows.Count() > 0 Then
                            CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                        Else
                            CallTypeUsingDB = "Extra Help"
                        End If

                    End If
                    If rd("CB_CallTime").ToString = "3" Then
                        starttime_CB = rd("DiffMin").ToString

                        Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & items & "' and `CallType`= '" & rd("CB_CallTime").ToString & "'")
                        If CheckCallType.Rows.Count() > 0 Then
                            CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                        Else
                            CallTypeUsingDB = "Code Blue"
                        End If

                    End If

                    If rd("CB_CallTime").ToString = "4" Then
                        starttime_CB = rd("DiffMin").ToString

                        Dim CheckCallType As DataTable = GetData("Select * FROM `CallType` WHERE `RoomNo`= '" & items & "' and `CallType`= '" & rd("CB_CallTime").ToString & "'")
                        If CheckCallType.Rows.Count() > 0 Then
                            CallTypeUsingDB = CheckCallType.Rows(0).Item("Call")
                        Else
                            CallTypeUsingDB = "Wash Room"
                        End If

                    End If
                    If rd("AckTime").ToString = "0" Then
                        Endtime = rd("DiffMin").ToString
                        Endtime_CB = rd("DiffMin").ToString
                        Endtime_EM = rd("DiffMin").ToString
                        If starttime <> "" Then
                            Dim ST As DateTime = Convert.ToDateTime(starttime)
                            Dim ET As DateTime = Convert.ToDateTime(Endtime)
                            Dim TimeDiff As System.TimeSpan = ET - ST
                            

                            dt.Rows.Add(count, items, CallTypeUsingDB, starttime.ToString, Endtime.ToString, TimeDiff)
                            starttime = ""
                            Endtime = ""
                            count = count + 1
                        End If


                    End If

                End While
               
            Catch ex As Exception
                'MsgBox(ex.Message)
            End Try
            Dim datasource As New ReportDataSource("DataSet1", dt)
            Me.ReportViewer1.LocalReport.DataSources.Clear()
            Me.ReportViewer1.ZoomPercent = 100%
            Me.ReportViewer1.LocalReport.DataSources.Add(datasource)
            Me.ReportViewer1.RefreshReport()

            conn.Close()
        End If


    End Sub

    Private Sub Report_Load_1()

    End Sub
End Class