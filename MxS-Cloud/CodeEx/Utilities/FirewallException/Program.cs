using FirewallException.Models;
using Microsoft.Win32;
using NetFwTypeLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirewallException
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string inSitePath = GetInsitePath();
            string configFilePath = Directory.GetCurrentDirectory() + @"\appsettings.json";
            if (!File.Exists(configFilePath))
            {
                return;
            }
            ApplicationsInfo appsInfo = JsonConvert.DeserializeObject<ApplicationsInfo>(File.ReadAllText(configFilePath));

            foreach (ApplicationInfo appInfo in appsInfo?.Applications)
            {
                if (appInfo.IsInstalledInInsite)
                {
                    appInfo.ExePath = inSitePath + appInfo.ExePath;
                    appInfo.TokenGeneratorPath = inSitePath + appInfo.TokenGeneratorPath;
                }
                AddFirewallRule(appInfo.ExePath, appInfo.Name, appInfo.Description);

                if (appInfo.TokenGeneratorPath != "")
                {
                    AddFirewallRule(appInfo.TokenGeneratorPath, appInfo.Name.Replace("_", "TokenGenerator_"), appInfo.Description + " Token Generator");
                }
            }
        }

        private static string GetInsitePath()
        {
            string strDirectoryInsiteDirectoryResides = "";
            RegistryKey RegKey = Registry.LocalMachine;
            object buf = null;

            RegKey = RegKey.OpenSubKey("SOFTWARE\\IDAS");

            if (RegKey != null)
            {
                buf = RegKey.GetValue("IDASPATH");
                if (buf != null)
                {
                    strDirectoryInsiteDirectoryResides = (string)buf;
                }
                else
                {
                    strDirectoryInsiteDirectoryResides = ".\\";
                }
                RegKey.Close();
            }
            else
            {
                strDirectoryInsiteDirectoryResides = ".\\";
            }

            return strDirectoryInsiteDirectoryResides;
        }


        private static void AddFirewallRule(string exePath, string name, string description)
        {
            try
            {
                if (File.Exists(exePath))
                {
                    List<string> namesToRemove = GetNamesToRemove(exePath);
                    RemoveRules(namesToRemove);
                    CreateRule(exePath, name, description);
                }
                else
                {
                    Console.WriteLine($"Skipped adding {name} to firewall as the exe doesn't exist at {exePath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding {name} to firewall: {ex.Message}");
            }
        }

        private static void CreateRule(string exePath, string name, string description)
        {
            INetFwRule firewallRule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));
            INetFwPolicy2 firewallPolicy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));
            firewallRule.ApplicationName = exePath;
            firewallRule.Action = NET_FW_ACTION_.NET_FW_ACTION_ALLOW;
            firewallRule.Description = description;
            firewallRule.Enabled = true;
            firewallRule.InterfaceTypes = "All";
            firewallRule.Name = name;

            firewallPolicy.Rules.Remove(firewallRule.Name);
            firewallPolicy.Rules.Add(firewallRule);
            Console.WriteLine($"Successfully added {name} to firewall");
        }

        private static void RemoveRules(List<string> namesToRemove)
        {
            foreach (string nameToRemove in namesToRemove)
            {
                INetFwRule firewallRule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));
                INetFwPolicy2 firewallPolicy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));
                firewallPolicy.Rules.Remove(nameToRemove);
            }
        }

        private static List<string> GetNamesToRemove(string exePath)
        {
            INetFwRule firewallRule = (INetFwRule)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FWRule"));
            INetFwPolicy2 firewallPolicy = (INetFwPolicy2)Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));
            var currentProfiles = firewallPolicy.CurrentProfileTypes;

            List<string> namesToRemove = new List<string>();
            foreach (INetFwRule rule in firewallPolicy.Rules)
            {
                if (rule != null && !string.IsNullOrEmpty(rule.ApplicationName) && !string.IsNullOrEmpty(rule.Name) && rule.ApplicationName.Equals(exePath, StringComparison.OrdinalIgnoreCase))
                {
                    namesToRemove.Add(rule.Name);
                }
            }

            return namesToRemove;
        }
    }
}
