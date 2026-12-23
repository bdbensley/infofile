' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.IO
Imports System.Windows.Forms

Namespace InfoFile

    ' Entry point.
    '   InfoFile.exe [database.db]
    '   InfoFile.exe --demo <path>   write a fresh demo database, exit
    ' With no argument: infofile.db beside the program if it exists,
    ' otherwise %AppData%\InfoFile\infofile.db (created clean, with
    ' no files, on first run).
    Public Module Program

        <STAThread>
        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso args(0) = "--demo" Then
                Try
                    If File.Exists(args(1)) Then File.Delete(args(1))
                    Dim demo As New Db(args(1),
                                       AddressOf Provider.CreateConnection)
                    demo.SeedDemo()
                    Environment.ExitCode = 0
                Catch
                    Environment.ExitCode = 1
                End Try
                Return
            End If
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.Run(New FMain(args))
        End Sub

        Public Function DefaultDbPath() As String
            Dim beside = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                      "infofile.db")
            If File.Exists(beside) Then Return beside
            Return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "InfoFile", "infofile.db")
        End Function

    End Module

End Namespace
