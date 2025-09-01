Imports System.Text
Imports FCS_Classes

<TestClass()>
Public Class UnitTestUpload

    <TestMethod()>
    Public Sub TestNewInstance()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Try
            MasterUpload = New FCS_Classes.FCSUpload
            Assert.IsTrue(MasterUpload IsNot Nothing)
        Catch ex As Exception
            Assert.Fail()
        End Try
    End Sub

    <TestMethod()>
    Public Sub TestSelectAValidUser()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ProcessNewUser("plugged")
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            Assert.AreEqual(MasterUpload.CacheUser, "plugged")
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestProcessNewData()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Try
            Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Evaluate_Path(path)

            Assert.AreEqual(FCS_Classes.FCSUpload.LocalData.Orig_Path, path)
        Catch ex As Exception
            Assert.Fail()
        End Try
    End Sub

    <TestMethod()>
    Public Sub TestCacheExists()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Try
            Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.ClearCache()
            MasterUpload.Evaluate_Path(path)
            Assert.IsTrue(MasterUpload.CacheDataExists())
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestStandardRename()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Try
            Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.ClearCache()
            MasterUpload.Evaluate_Path(path)
            If (FCS_Classes.FCSUpload.CacheRun.StandardRename()) Then
                Assert.IsTrue(FCS_Classes.FCSUpload.CacheRun.RenameCount > 0)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestMergeProtocol()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\VanLaethemF"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\vanlaetf\Settings\Tables\vanlaetf_130624.xml"
        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.ClearCache()
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then
                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()
                Assert.IsTrue(True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestAssignRun()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.ClearCache()
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then
                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()
                MasterUpload.AssignedRun = mTestRun
                Assert.AreEqual(MasterUpload.AssignedRun, mTestRun)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try


    End Sub

    <TestMethod()>
    Public Sub TestDataUserUpload()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then
                MasterUpload.ProcessNewUser(user)
                MasterUpload.AssignedUser = user
                MasterUpload.Run_User_Select(MasterUpload.CacheUser)

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.StartUpload()
                Assert.IsTrue(System.IO.Directory.Exists(MasterUpload.UploadTargetPath))
                System.IO.Directory.Delete(target, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try


    End Sub

    <TestMethod()>
    Public Sub TestUserDataUpload()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.StartUpload()
                Assert.IsTrue(MasterUpload.VerifyTransfer())
                System.IO.Directory.Delete(target, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestClearUpload()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.StartUpload()
                Assert.IsTrue(MasterUpload.VerifyTransfer())
                Assert.IsTrue(MasterUpload.ClearTransfer)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestUploadEmail()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.StartUpload()
                MasterUpload.BackupFCSData()
                '                MasterUpload.SendEmail()

                Assert.IsTrue(MasterUpload.VerifyTransfer())
                Assert.IsTrue(MasterUpload.ClearTransfer)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    Private mTestRun = "R00100"

    <TestMethod()>
    Public Sub TestClearBackup()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Dim backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.BackupFCSData()
                Assert.IsTrue(MasterUpload.ClearBackup)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestUserDataBackup()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Dim backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.BackupFCSData()
                Assert.IsTrue(System.IO.Directory.Exists(MasterUpload.Backup_Path))
                Assert.IsTrue(MasterUpload.VerifyBackup())
                System.IO.Directory.Delete(backup, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestVerifyFailedBackupII()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Dim backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

        Try
            If System.IO.Directory.Exists(backup) Then System.IO.Directory.Delete(backup, True)
            If System.IO.Directory.Exists(target) Then System.IO.Directory.Delete(target, True)
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.UpLoad()
                MasterUpload.BadBackup()
                '                MasterUpload.SendEmail()
                Assert.IsTrue(Not MasterUpload.VerifyBackup())
                If System.IO.Directory.Exists(backup) Then System.IO.Directory.Delete(backup, True)
                If System.IO.Directory.Exists(target) Then System.IO.Directory.Delete(target, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    <TestMethod()>
    Public Sub TestVerifyTransfer()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Dim backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.BackupFCSData()
                Assert.IsTrue(System.IO.Directory.Exists(MasterUpload.Backup_Path))
                System.IO.File.Delete(System.IO.Directory.GetFiles(MasterUpload.Backup_Path)(0))
                Assert.IsTrue(Not MasterUpload.VerifyBackup())
                System.IO.Directory.Delete(backup, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub


    <TestMethod()>
    Public Sub TestVerifyFailedBackup()

        Dim MasterUpload As FCS_Classes.FCSUpload
        Dim path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
        Dim table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
        Dim target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
        Dim user = "plugged"

        Dim backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user
            MasterUpload.Run_User_Select(MasterUpload.CacheUser)
            MasterUpload.Evaluate_Path(path)
            If FCS_Classes.FCSUpload.CacheRun IsNot Nothing Then

                FCS_Classes.FCSUpload.CacheRun.Protocol = New FCSTable(table)
                FCS_Classes.FCSUpload.CacheRun.IncorporateProtocol()

                MasterUpload.AssignedRun = mTestRun
                MasterUpload.SourcePath = MasterUpload.CacheUserPath
                MasterUpload.BackupFCSData()
                Assert.IsTrue(System.IO.Directory.Exists(MasterUpload.Backup_Path))
                System.IO.File.Delete(System.IO.Directory.GetFiles(MasterUpload.Backup_Path)(0))
                Assert.IsTrue(Not MasterUpload.VerifyBackup())
                System.IO.Directory.Delete(backup, True)
            Else
                Assert.Fail()
            End If
        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

    Private path = "M:\FCS Upload Test Runs\P22300031_15-JUN-2012_17!30_campbellja_R00007"
    Private table = "\\NCI-01855598.nih.gov\Root2\Users\plugged\Settings\Tables\gegonnea_100719.xml"
    Private target = "\\NCI-01855598.nih.gov\Upload\FCSRun\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"
    Private user = "plugged"

    Private backup = "\\nciis-p001.nci.nih.gov\Group04\EIB\Branch99\FCSAria\plugged\P22300031_15-JUN-2012_17!30_SYSTEX_R00100"

    <TestMethod()>
    Public Sub TestReserveScan()

        Dim MasterUpload As FCS_Classes.FCSUpload

        Try
            MasterUpload = New FCS_Classes.FCSUpload
            MasterUpload.Init()
            MasterUpload.ClearCache()
            MasterUpload.ProcessNewUser(user)
            MasterUpload.AssignedUser = user

            Assert.IsTrue(Not MasterUpload.ReserveList.Count = 0)

        Catch ex As Exception
            Assert.Fail()
        End Try

    End Sub

End Class
