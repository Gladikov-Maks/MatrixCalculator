using System;
using Foundation;
using UIKit;

namespace MatrixCalculator
{
    [Register("AppDelegate")]
    public class AppDelegate : UIApplicationDelegate
    {
        public override UIWindow Window { get; set; }
        
        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            Window = new UIWindow(UIScreen.MainScreen.Bounds);
            
            var tabController = new UITabBarController();
            
            var mainVC = new ViewController();
            mainVC.Title = "Basic";
            mainVC.TabBarItem = new UITabBarItem("Basic", UIImage.GetSystemImage("plus.slash.minus"), 0);
            
            var advancedVC = new MatrixOperationsViewController();
            advancedVC.Title = "Advanced";
            advancedVC.TabBarItem = new UITabBarItem("Advanced", UIImage.GetSystemImage("function"), 1);
            
            tabController.ViewControllers = new UIViewController[] 
            {
                new UINavigationController(mainVC),
                new UINavigationController(advancedVC)
            };
            
            Window.RootViewController = tabController;
            Window.MakeKeyAndVisible();
            
            return true;
        }
    }
}