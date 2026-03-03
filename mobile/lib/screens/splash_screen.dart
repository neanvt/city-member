import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../providers/auth_provider.dart';
import '../routes/app_router.dart';

class SplashScreen extends StatefulWidget {
  const SplashScreen({super.key});

  @override
  State<SplashScreen> createState() => _SplashScreenState();
}

class _SplashScreenState extends State<SplashScreen> {
  @override
  void initState() {
    super.initState();
    _navigateBasedOnAuthState();
  }

  Future<void> _navigateBasedOnAuthState() async {
    final authProvider = Provider.of<AuthProvider>(context, listen: false);

    // Wait for auth initialization
    while (!authProvider.isInitialized) {
      await Future.delayed(const Duration(milliseconds: 100));
    }

    if (mounted) {
      if (authProvider.isAuthenticated) {
        // User is already logged in, go to city selection
        Navigator.of(
          context,
        ).pushNamedAndRemoveUntil(AppRouter.citySelection, (route) => false);
      } else {
        // User is not logged in, go to login screen
        Navigator.of(
          context,
        ).pushNamedAndRemoveUntil(AppRouter.login, (route) => false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = isDark
        ? const Color(0xFF101922)
        : const Color(0xFFF6F7F8);
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);

    return Scaffold(
      backgroundColor: scaffoldBg,
      body: Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            // App Logo/Icon
            Container(
              width: 120,
              height: 120,
              decoration: BoxDecoration(
                color: const Color(0xFF137FEC),
                borderRadius: BorderRadius.circular(60),
                boxShadow: [
                  BoxShadow(
                    color: const Color(0xFF137FEC).withOpacity(0.3),
                    blurRadius: 20,
                    offset: const Offset(0, 10),
                  ),
                ],
              ),
              child: const Icon(
                Icons.location_city,
                color: Colors.white,
                size: 60,
              ),
            ),

            const SizedBox(height: 32),

            // App Name
            Text(
              'City Member',
              style: TextStyle(
                fontSize: 32,
                fontWeight: FontWeight.bold,
                color: textColor,
              ),
            ),

            const SizedBox(height: 8),

            // Tagline
            Text(
              'Connect with your community',
              style: TextStyle(fontSize: 16, color: textColor.withOpacity(0.7)),
            ),

            const SizedBox(height: 48),

            // Loading Indicator
            const CircularProgressIndicator(
              valueColor: AlwaysStoppedAnimation<Color>(Color(0xFF137FEC)),
            ),
          ],
        ),
      ),
    );
  }
}
