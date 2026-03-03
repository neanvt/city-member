import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'business_detail_page.dart';

class MemberDetailPage extends StatefulWidget {
  final String memberName;
  final String memberId;
  final String designation;
  final String address;
  final String? spouseName;
  final String? spousePhoto;
  final String? memberPhoto;
  final String dateOfBirth;
  final String? dateOfMarriage;
  final String occupation;
  final String? businessName;
  final String? committee;
  final String phoneNumber;
  final String? whatsappNumber;
  final bool showSpouseInfo;

  const MemberDetailPage({
    super.key,
    required this.memberName,
    required this.memberId,
    required this.designation,
    required this.address,
    this.spouseName,
    this.spousePhoto,
    this.memberPhoto,
    required this.dateOfBirth,
    this.dateOfMarriage,
    required this.occupation,
    this.businessName,
    this.committee,
    required this.phoneNumber,
    this.whatsappNumber,
    this.showSpouseInfo = true,
  });

  @override
  State<MemberDetailPage> createState() => _MemberDetailPageState();
}

class _MemberDetailPageState extends State<MemberDetailPage> {
  late final Color textColor;
  late final Color subtitleColor;
  late final Color borderColor;
  late final Color cardBg;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    final isDark = Theme.of(context).brightness == Brightness.dark;
    textColor = isDark ? const Color(0xFFF9FAFB) : const Color(0xFF374151);
    subtitleColor = isDark ? const Color(0xFF9CA3AF) : const Color(0xFF6B7280);
    borderColor = isDark ? const Color(0xFF374151) : const Color(0xFFD1D5DB);
    cardBg = isDark ? const Color(0xFF374151) : Colors.white;
  }

  void _makePhoneCall(String phoneNumber) {
    // Simple phone call functionality - in a real app you'd use url_launcher
    debugPrint('Calling: $phoneNumber');
    // You can add actual phone call functionality here when url_launcher is available
  }

  void _openWhatsApp(String phoneNumber) {
    // Simple WhatsApp functionality - in a real app you'd use url_launcher
    debugPrint('Opening WhatsApp: $phoneNumber');
    // You can add actual WhatsApp functionality here when url_launcher is available
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final scaffoldBg = isDark
        ? const Color(0xFF101922)
        : const Color(0xFFF6F7F8);

    return Scaffold(
      backgroundColor: scaffoldBg,
      body: SafeArea(
        child: Stack(
          children: [
            Column(
              children: [
                // Header
                Container(
                  decoration: BoxDecoration(
                    color: scaffoldBg,
                    border: Border(bottom: BorderSide(color: borderColor)),
                  ),
                  child: Padding(
                    padding: const EdgeInsets.all(16.0),
                    child: Row(
                      children: [
                        IconButton(
                          onPressed: () => Navigator.of(context).pop(),
                          icon: Icon(Icons.arrow_back, color: textColor),
                        ),
                        Expanded(
                          child: Text(
                            'Member Profile',
                            textAlign: TextAlign.center,
                            style: TextStyle(
                              fontSize: 18,
                              fontWeight: FontWeight.bold,
                              color: textColor,
                            ),
                          ),
                        ),
                        const SizedBox(width: 48),
                      ],
                    ),
                  ),
                ),

                // Main content
                Expanded(
                  child: SingleChildScrollView(
                    physics: const ClampingScrollPhysics(),
                    child: Padding(
                      padding: const EdgeInsets.all(24.0),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          // Profile section
                          _buildProfileSection(),

                          const SizedBox(height: 24),

                          // Personal Information
                          _buildSectionTitle('Personal Information'),
                          _buildPersonalInfoSection(),

                          const SizedBox(height: 24),

                          // Business Information
                          _buildSectionTitle('Business Information'),
                          _buildBusinessInfoSection(),
                        ],
                      ),
                    ),
                  ),
                ),
              ],
            ),

            // Floating Action Buttons
            Positioned(
              bottom: 16,
              right: 16,
              child: Column(
                mainAxisSize: MainAxisSize.min,
                children: [
                  // WhatsApp button
                  Container(
                    margin: const EdgeInsets.only(bottom: 12),
                    child: FloatingActionButton(
                      heroTag: "whatsapp",
                      onPressed: () => _openWhatsApp(
                        widget.whatsappNumber ?? widget.phoneNumber,
                      ),
                      backgroundColor: const Color(0xFF25D366),
                      child: const FaIcon(
                        FontAwesomeIcons.whatsapp,
                        color: Colors.white,
                      ),
                    ),
                  ),

                  // Call button
                  FloatingActionButton(
                    heroTag: "call",
                    onPressed: () => _makePhoneCall(widget.phoneNumber),
                    backgroundColor: const Color(0xFF137FEC),
                    child: const FaIcon(
                      FontAwesomeIcons.phone,
                      color: Colors.white,
                    ),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildProfileSection() {
    return Column(
      children: [
        // Photos
        Row(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            // Member photo
            Container(
              width: 96,
              height: 96,
              decoration: BoxDecoration(
                shape: BoxShape.circle,
                color: const Color(0xFF137FEC),
                image: widget.memberPhoto != null
                    ? DecorationImage(
                        image: NetworkImage(widget.memberPhoto!),
                        fit: BoxFit.cover,
                      )
                    : null,
              ),
              child: widget.memberPhoto == null
                  ? Text(
                      widget.memberName.isNotEmpty
                          ? widget.memberName[0].toUpperCase()
                          : 'M',
                      style: const TextStyle(
                        fontSize: 36,
                        color: Colors.white,
                        fontWeight: FontWeight.bold,
                      ),
                      textAlign: TextAlign.center,
                    )
                  : null,
            ),

            if (widget.showSpouseInfo &&
                widget.spouseName != null &&
                widget.spousePhoto != null) ...[
              const SizedBox(width: 16),
              // Spouse photo
              Container(
                width: 96,
                height: 96,
                decoration: BoxDecoration(
                  shape: BoxShape.circle,
                  color: const Color(0xFFE91E63),
                  image: DecorationImage(
                    image: NetworkImage(widget.spousePhoto!),
                    fit: BoxFit.cover,
                  ),
                ),
              ),
            ],
          ],
        ),

        const SizedBox(height: 16),

        // Member info
        Column(
          children: [
            Text(
              widget.memberName,
              style: TextStyle(
                fontSize: 24,
                fontWeight: FontWeight.bold,
                color: textColor,
              ),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 8),
            Text(
              'Member ID: ${widget.memberId}',
              style: TextStyle(fontSize: 14, color: subtitleColor),
            ),
            Text(
              'Member since 2021',
              style: TextStyle(fontSize: 12, color: subtitleColor),
            ),
          ],
        ),

        const SizedBox(height: 16),

        // Social media icons - horizontally aligned and centered
        Center(
          child: Wrap(
            alignment: WrapAlignment.center,
            spacing: 8.0,
            runSpacing: 8.0,
            children: [
              _buildSocialIcon(
                icon: FontAwesomeIcons.phone,
                color: const Color(0xFF4285F4),
                onTap: () => _makePhoneCall(widget.phoneNumber),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.whatsapp,
                color: const Color(0xFF25D366),
                onTap: () =>
                    _openWhatsApp(widget.whatsappNumber ?? widget.phoneNumber),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.facebook,
                color: const Color(0xFF1877F2),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.instagram,
                color: const Color(0xFFE4405F),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.linkedin,
                color: const Color(0xFF0077B5),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.envelope,
                color: const Color(0xFF6B7280),
              ),
              _buildSocialIcon(
                icon: FontAwesomeIcons.building,
                color: const Color(0xFFFBC02D),
                onTap: widget.businessName != null
                    ? () => Navigator.of(context).push(
                        MaterialPageRoute(
                          builder: (context) => BusinessDetailPage(
                            businessName: widget.businessName!,
                            ownerName: widget.memberName,
                            phoneNumber: widget.phoneNumber,
                            whatsappNumber: widget.whatsappNumber,
                            email:
                                'info@${widget.businessName!.toLowerCase().replaceAll(' ', '')}.com',
                            website:
                                'https://www.${widget.businessName!.toLowerCase().replaceAll(' ', '')}.com',
                            description:
                                'Professional ${widget.occupation} services with years of experience in delivering quality solutions to clients across various industries.',
                            address: widget.address,
                          ),
                        ),
                      )
                    : null,
              ),
            ],
          ),
        ),
      ],
    );
  }

  Widget _buildSocialIcon({
    required IconData icon,
    required Color color,
    VoidCallback? onTap,
  }) {
    return Container(
      margin: const EdgeInsets.symmetric(horizontal: 4),
      child: InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(20),
        child: Container(
          width: 40,
          height: 40,
          decoration: BoxDecoration(shape: BoxShape.circle, color: color),
          child: Icon(icon, color: Colors.white, size: 20),
        ),
      ),
    );
  }

  Widget _buildSectionTitle(String title) {
    return Padding(
      padding: const EdgeInsets.only(left: 8, bottom: 8),
      child: Text(
        title.toUpperCase(),
        style: TextStyle(
          fontSize: 12,
          fontWeight: FontWeight.w600,
          color: subtitleColor,
          letterSpacing: 0.5,
        ),
      ),
    );
  }

  Widget _buildPersonalInfoSection() {
    return Container(
      decoration: BoxDecoration(
        color: cardBg,
        borderRadius: BorderRadius.circular(8),
      ),
      child: Column(
        children: [
          _buildInfoRow(
            icon: FontAwesomeIcons.user,
            title: widget.memberName,
            subtitle: 'Designation: ${widget.designation}',
          ),
          _buildDivider(),
          _buildInfoRow(
            icon: FontAwesomeIcons.locationDot,
            title: 'Address',
            subtitle: widget.address,
          ),
          if (widget.showSpouseInfo && widget.spouseName != null) ...[
            _buildDivider(),
            _buildInfoRow(
              icon: FontAwesomeIcons.users,
              title: 'Spouse Name',
              subtitle: widget.spouseName!,
            ),
          ],
          _buildDivider(),
          _buildInfoRow(
            icon: FontAwesomeIcons.cakeCandles,
            title: 'Date of Birth',
            subtitle: widget.dateOfBirth,
          ),
          if (widget.dateOfMarriage != null) ...[
            _buildDivider(),
            _buildInfoRow(
              icon: FontAwesomeIcons.heart,
              title: 'Date of Marriage',
              subtitle: widget.dateOfMarriage!,
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildBusinessInfoSection() {
    return Container(
      decoration: BoxDecoration(
        color: cardBg,
        borderRadius: BorderRadius.circular(8),
      ),
      child: Column(
        children: [
          _buildInfoRow(
            icon: FontAwesomeIcons.briefcase,
            title: 'Occupation',
            subtitle: widget.occupation,
          ),
          if (widget.businessName != null) ...[
            _buildDivider(),
            _buildInfoRow(
              icon: FontAwesomeIcons.building,
              title: 'Business Name',
              subtitle: widget.businessName!,
            ),
          ],
          if (widget.committee != null) ...[
            _buildDivider(),
            _buildInfoRow(
              icon: FontAwesomeIcons.users,
              title: 'Committee',
              subtitle: widget.committee!,
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildInfoRow({
    required IconData icon,
    required String title,
    required String subtitle,
  }) {
    return Padding(
      padding: const EdgeInsets.all(16.0),
      child: Row(
        children: [
          Container(
            width: 40,
            height: 40,
            decoration: BoxDecoration(
              shape: BoxShape.circle,
              color: const Color(0xFF137FEC).withValues(alpha: 0.1),
            ),
            child: Icon(icon, color: const Color(0xFF137FEC), size: 20),
          ),
          const SizedBox(width: 16),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  title,
                  style: TextStyle(
                    fontWeight: FontWeight.w500,
                    color: textColor,
                  ),
                ),
                const SizedBox(height: 4),
                Text(
                  subtitle,
                  style: TextStyle(fontSize: 14, color: subtitleColor),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildDivider() {
    return Divider(
      height: 1,
      thickness: 1,
      color: borderColor,
      indent: 16,
      endIndent: 16,
    );
  }
}
