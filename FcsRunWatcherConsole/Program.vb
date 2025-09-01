Imports System
Imports Topshelf
Imports FcsRunWatcherCoreModel
Module Program
    Sub Main(args As String())

        Dim exitCode = HostFactory.Run(Sub(configurator)
                                           configurator.Service(Of FcsRunPathWatchInfo)(Sub(service)
                                                                                            service.ConstructUsing(Function(factory)
                                                                                                                       Return New FcsRunPathWatchInfo
                                                                                                                   End Function)
                                                                                            service.WhenStarted(Function(notifier, hostcontrol) As Boolean
                                                                                                                    Return notifier.Start(hostcontrol)
                                                                                                                End Function)
                                                                                            service.WhenStopped(Function(notifier, hostcontrol) As Boolean
                                                                                                                    Return notifier.Stop(hostcontrol)
                                                                                                                End Function)
                                                                                        End Sub)
                                           configurator.RunAsNetworkService
                                           configurator.SetServiceName("FCSRunWatcherInfo")
                                           configurator.SetDisplayName("FCS Run Watcher Info")
                                           configurator.SetDescription("Watching for new Fcs Runs")
                                           configurator.DependsOnMsSql()
                                       End Sub)
        Dim exitCodeValue As Integer = Convert.ChangeType(exitCode, exitCode.GetTypeCode)
        Environment.ExitCode = exitCodeValue

    End Sub

End Module
