import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import '../../providers/auth_provider.dart';
import '../../models/user.dart';

class UserProfileScreen extends StatelessWidget {
  const UserProfileScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark
        ? const Color(0xFFF9FAFB)
        : const Color(0xFF374151);
    final subtitleColor = isDark
        ? const Color(0xFF9CA3AF)
        : const Color(0xFF6B7280);
    final cardBg = isDark ? const Color(0xFF374151) : Colors.white;
    final scaffoldBg = Theme.of(context).scaffoldBackgroundColor;

    return Scaffold(
      appBar: AppBar(
        title: Text(
          'Profile',
          style: TextStyle(color: textColor, fontWeight: FontWeight.w600),
        ),
        backgroundColor: scaffoldBg,
        elevation: 0,
        iconTheme: IconThemeData(color: textColor),
        actions: [
          IconButton(
            icon: const FaIcon(FontAwesomeIcons.gear),
            onPressed: () {
              // Navigate to settings
            },
          ),
        ],
      ),
      body: Consumer<AuthProvider>(
        builder: (context, authProvider, child) {
          final user = authProvider.currentUser;

          if (user == null) {
            return Center(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Icon(Icons.person_outline, size: 80, color: subtitleColor),
                  const SizedBox(height: 16),
                  Text(
                    'Please login to view profile',
                    style: TextStyle(fontSize: 18, color: subtitleColor),
                  ),
                ],
              ),
            );
          }

          return SingleChildScrollView(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                // Profile Header Card
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(20),
                  decoration: BoxDecoration(
                    color: cardBg,
                    borderRadius: BorderRadius.circular(16),
                    boxShadow: [
                      BoxShadow(
                        color: Colors.black.withOpacity(0.1),
                        blurRadius: 8,
                        offset: const Offset(0, 2),
                      ),
                    ],
                  ),
                  child: Column(
                    children: [
                      // Profile Picture
                      Stack(
                        children: [
                          CircleAvatar(
                            radius: 50,
                            backgroundColor: const Color(
                              0xFF137FEC,
                            ).withOpacity(0.1),
                            child: user.member?.memberPhoto != null
                                ? ClipOval(
                                    child: Image.network(
                                      user.member!.memberPhoto!,
                                      width: 100,
                                      height: 100,
                                      fit: BoxFit.cover,
                                      errorBuilder:
                                          (context, error, stackTrace) =>
                                              _buildDefaultAvatar(
                                                user,
                                                textColor,
                                              ),
                                    ),
                                  )
                                : _buildDefaultAvatar(user, textColor),
                          ),
                          Positioned(
                            bottom: 0,
                            right: 0,
                            child: Container(
                              padding: const EdgeInsets.all(4),
                              decoration: BoxDecoration(
                                color: const Color(0xFF137FEC),
                                shape: BoxShape.circle,
                                border: Border.all(color: cardBg, width: 2),
                              ),
                              child: const Icon(
                                Icons.camera_alt,
                                size: 16,
                                color: Colors.white,
                              ),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 16),

                      // Name and Username
                      Text(
                        user.name,
                        style: TextStyle(
                          fontSize: 24,
                          fontWeight: FontWeight.bold,
                          color: textColor,
                        ),
                      ),
                      const SizedBox(height: 4),
                      Text(
                        '@${user.username}',
                        style: TextStyle(fontSize: 16, color: subtitleColor),
                      ),
                      const SizedBox(height: 16),

                      // Edit Profile Button
                      ElevatedButton.icon(
                        onPressed: () {
                          // TODO: Navigate to edit profile screen
                          ScaffoldMessenger.of(context).showSnackBar(
                            const SnackBar(
                              content: Text('Edit profile coming soon!'),
                            ),
                          );
                        },
                        icon: const FaIcon(
                          FontAwesomeIcons.penToSquare,
                          size: 16,
                        ),
                        label: const Text('Edit Profile'),
                        style: ElevatedButton.styleFrom(
                          backgroundColor: const Color(0xFF137FEC),
                          foregroundColor: Colors.white,
                          padding: const EdgeInsets.symmetric(
                            horizontal: 24,
                            vertical: 12,
                          ),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(25),
                          ),
                        ),
                      ),
                    ],
                  ),
                ),

                const SizedBox(height: 20),

                // Contact Information
                _buildInfoCard(
                  context: context,
                  title: 'Contact Information',
                  icon: FontAwesomeIcons.addressCard,
                  cardBg: cardBg,
                  textColor: textColor,
                  subtitleColor: subtitleColor,
                  children: [
                    _buildInfoRow(
                      icon: FontAwesomeIcons.envelope,
                      label: 'Email',
                      value: user.email,
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                    ),
                    _buildInfoRow(
                      icon: FontAwesomeIcons.phone,
                      label: 'Phone',
                      value: user.phone,
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                    ),
                    _buildInfoRow(
                      icon: FontAwesomeIcons.locationDot,
                      label: 'Address',
                      value: _formatAddress(user),
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                    ),
                  ],
                ),

                const SizedBox(height: 16),

                // Account Information
                _buildInfoCard(
                  context: context,
                  title: 'Account Information',
                  icon: FontAwesomeIcons.user,
                  cardBg: cardBg,
                  textColor: textColor,
                  subtitleColor: subtitleColor,
                  children: [
                    _buildInfoRow(
                      icon: FontAwesomeIcons.userTag,
                      label: 'User Type',
                      value: user.userType?.name ?? 'Member',
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                    ),
                    _buildInfoRow(
                      icon: FontAwesomeIcons.calendar,
                      label: 'Member Since',
                      value: _formatDate(user.createdOn),
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                    ),
                    _buildInfoRow(
                      icon: FontAwesomeIcons.circleCheck,
                      label: 'Status',
                      value: user.isActive ? 'Active' : 'Inactive',
                      textColor: textColor,
                      subtitleColor: subtitleColor,
                      valueColor: user.isActive ? Colors.green : Colors.red,
                    ),
                  ],
                ),

                const SizedBox(height: 16),

                // Organizations
                if (authProvider.organizations.isNotEmpty)
                  _buildInfoCard(
                    context: context,
                    title: 'Organizations',
                    icon: FontAwesomeIcons.building,
                    cardBg: cardBg,
                    textColor: textColor,
                    subtitleColor: subtitleColor,
                    children: authProvider.organizations
                        .map(
                          (org) => _buildInfoRow(
                            icon: FontAwesomeIcons.users,
                            label: org.name,
                            value: org.city,
                            textColor: textColor,
                            subtitleColor: subtitleColor,
                          ),
                        )
                        .toList(),
                  ),

                const SizedBox(height: 32),

                // Logout Button
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton.icon(
                    onPressed: () async {
                      final shouldLogout = await showDialog<bool>(
                        context: context,
                        builder: (context) => AlertDialog(
                          title: const Text('Logout'),
                          content: const Text(
                            'Are you sure you want to logout?',
                          ),
                          actions: [
                            TextButton(
                              onPressed: () => Navigator.of(context).pop(false),
                              child: const Text('Cancel'),
                            ),
                            ElevatedButton(
                              onPressed: () => Navigator.of(context).pop(true),
                              style: ElevatedButton.styleFrom(
                                backgroundColor: Colors.red,
                              ),
                              child: const Text('Logout'),
                            ),
                          ],
                        ),
                      );

                      if (shouldLogout == true) {
                        await authProvider.logout();
                        if (context.mounted) {
                          Navigator.of(
                            context,
                          ).popUntil((route) => route.isFirst);
                        }
                      }
                    },
                    icon: const FaIcon(FontAwesomeIcons.rightFromBracket),
                    label: const Text('Logout'),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.red,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(vertical: 16),
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(12),
                      ),
                    ),
                  ),
                ),
              ],
            ),
          );
        },
      ),
    );
  }

  Widget _buildDefaultAvatar(User user, Color textColor) {
    return Icon(Icons.person, size: 60, color: textColor.withOpacity(0.7));
  }

  Widget _buildInfoCard({
    required BuildContext context,
    required String title,
    required IconData icon,
    required Color cardBg,
    required Color textColor,
    required Color subtitleColor,
    required List<Widget> children,
  }) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        color: cardBg,
        borderRadius: BorderRadius.circular(12),
        boxShadow: [
          BoxShadow(
            color: Colors.black.withOpacity(0.05),
            blurRadius: 4,
            offset: const Offset(0, 2),
          ),
        ],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              FaIcon(icon, color: const Color(0xFF137FEC), size: 20),
              const SizedBox(width: 12),
              Text(
                title,
                style: TextStyle(
                  fontSize: 18,
                  fontWeight: FontWeight.w600,
                  color: textColor,
                ),
              ),
            ],
          ),
          const SizedBox(height: 16),
          ...children,
        ],
      ),
    );
  }

  Widget _buildInfoRow({
    required IconData icon,
    required String label,
    required String value,
    required Color textColor,
    required Color subtitleColor,
    Color? valueColor,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          FaIcon(icon, size: 16, color: subtitleColor),
          const SizedBox(width: 12),
          Expanded(
            flex: 2,
            child: Text(
              label,
              style: TextStyle(fontSize: 14, color: subtitleColor),
            ),
          ),
          Expanded(
            flex: 3,
            child: Text(
              value,
              style: TextStyle(
                fontSize: 14,
                fontWeight: FontWeight.w500,
                color: valueColor ?? textColor,
              ),
            ),
          ),
        ],
      ),
    );
  }

  String _formatAddress(User user) {
    final parts = <String>[];
    if (user.member?.address?.isNotEmpty == true)
      parts.add(user.member!.address!);
    if (user.member?.city?.isNotEmpty == true) parts.add(user.member!.city!);
    if (user.member?.state?.isNotEmpty == true) parts.add(user.member!.state!);
    if (user.member?.country?.isNotEmpty == true)
      parts.add(user.member!.country!);

    return parts.isEmpty ? 'Not provided' : parts.join(', ');
  }

  String _formatDate(DateTime date) {
    return '${date.day}/${date.month}/${date.year}';
  }
}
