import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';

// ignore_for_file: sized_box_for_whitespace

class BusinessDetailPage extends StatefulWidget {
  final String businessName;
  final String ownerName;
  final String phoneNumber;
  final String? whatsappNumber;
  final String? email;
  final String? website;
  final String? description;
  final String? address;

  const BusinessDetailPage({
    super.key,
    required this.businessName,
    required this.ownerName,
    required this.phoneNumber,
    this.whatsappNumber,
    this.email,
    this.website,
    this.description,
    this.address,
  });

  @override
  State<BusinessDetailPage> createState() => _BusinessDetailPageState();
}

class _BusinessDetailPageState extends State<BusinessDetailPage> {
  late final Color textColor;
  late final Color subtitleColor;
  late final Color borderColor;
  late final Color cardBg;
  late int _currentImageIndex;

  // Sample business photos
  final List<String> _businessImages = [
    'https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=800',
    'https://images.unsplash.com/photo-1560472354-b33ff0c44a43?w=800',
    'https://images.unsplash.com/photo-1578662996442-48f60103fc96?w=800',
    'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800',
    'https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=800',
  ];

  // Sample products
  final List<Map<String, dynamic>> _products = [
    {
      'name': 'Premium Service Package',
      'price': '₹15,000',
      'description': 'Complete business solution package',
      'image':
          'https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=400',
    },
    {
      'name': 'Basic Consultation',
      'price': '₹2,500',
      'description': 'One-hour consultation session',
      'image':
          'https://images.unsplash.com/photo-1560472354-b33ff0c44a43?w=400',
    },
    {
      'name': 'Documentation Service',
      'price': '₹5,000',
      'description': 'Complete documentation assistance',
      'image':
          'https://images.unsplash.com/photo-1578662996442-48f60103fc96?w=400',
    },
    {
      'name': 'Support Package',
      'price': '₹8,000',
      'description': 'Monthly support and maintenance',
      'image':
          'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400',
    },
  ];

  // Sample offers
  final List<Map<String, dynamic>> _offers = [
    {
      'title': 'Early Bird Discount',
      'description': '20% off on all services for first 10 customers',
      'validity': 'Valid till Dec 31, 2024',
      'discount': '20% OFF',
    },
    {
      'title': 'Bulk Order Discount',
      'description': '15% discount on orders above ₹50,000',
      'validity': 'Valid till Jan 31, 2025',
      'discount': '15% OFF',
    },
    {
      'title': 'Referral Bonus',
      'description': 'Get 10% discount for every successful referral',
      'validity': 'Valid till Feb 28, 2025',
      'discount': '10% OFF',
    },
  ];

  @override
  void initState() {
    super.initState();
    _currentImageIndex = 0;
  }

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
    debugPrint('Calling: $phoneNumber');
  }

  void _openWhatsApp(String phoneNumber) {
    debugPrint('Opening WhatsApp: $phoneNumber');
  }

  void _openEmail(String email) {
    debugPrint('Opening Email: $email');
  }

  void _openWebsite(String website) {
    debugPrint('Opening Website: $website');
  }

  @override
  void dispose() {
    // Reset the current index to prevent state issues
    _currentImageIndex = 0;
    super.dispose();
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
        bottom: false,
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
                            widget.businessName,
                            textAlign: TextAlign.center,
                            style: TextStyle(
                              fontSize: 18,
                              fontWeight: FontWeight.bold,
                              color: textColor,
                            ),
                          ),
                        ),
                        Container(width: 48),
                      ],
                    ),
                  ),
                ),

                // Main content
                Expanded(
                  child: SingleChildScrollView(
                    physics: const ClampingScrollPhysics(),
                    child: ConstrainedBox(
                      constraints: BoxConstraints(
                        minHeight: MediaQuery.of(context).size.height - 200,
                      ),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          // Image Slider
                          _buildImageSlider(),

                          // Business Description
                          if (widget.description != null ||
                              widget.address != null)
                            Padding(
                              padding: const EdgeInsets.all(16.0),
                              child: Container(
                                decoration: BoxDecoration(
                                  color: cardBg,
                                  borderRadius: BorderRadius.circular(12),
                                ),
                                child: Padding(
                                  padding: const EdgeInsets.all(16.0),
                                  child: Column(
                                    crossAxisAlignment:
                                        CrossAxisAlignment.start,
                                    children: [
                                      Text(
                                        'About Business',
                                        style: TextStyle(
                                          fontSize: 18,
                                          fontWeight: FontWeight.bold,
                                          color: textColor,
                                        ),
                                      ),
                                      const SizedBox(height: 12),
                                      Text(
                                        widget.description ??
                                            'Professional business services with years of experience in delivering quality solutions to clients.',
                                        style: TextStyle(
                                          fontSize: 14,
                                          color: subtitleColor,
                                          height: 1.6,
                                        ),
                                      ),
                                      if (widget.address != null) ...[
                                        const SizedBox(height: 16),
                                        Row(
                                          children: [
                                            Icon(
                                              Icons.location_on,
                                              size: 16,
                                              color: subtitleColor,
                                            ),
                                            const SizedBox(width: 8),
                                            Expanded(
                                              child: Text(
                                                widget.address!,
                                                style: TextStyle(
                                                  fontSize: 14,
                                                  color: subtitleColor,
                                                ),
                                              ),
                                            ),
                                          ],
                                        ),
                                      ],
                                    ],
                                  ),
                                ),
                              ),
                            ),

                          // Products Section
                          Padding(
                            padding: const EdgeInsets.all(16.0),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  'Our Services',
                                  style: TextStyle(
                                    fontSize: 18,
                                    fontWeight: FontWeight.bold,
                                    color: textColor,
                                  ),
                                ),
                                const SizedBox(height: 12),
                                ListView.builder(
                                  shrinkWrap: true,
                                  physics: const NeverScrollableScrollPhysics(),
                                  itemCount: _products.length,
                                  itemBuilder: (context, index) {
                                    final product = _products[index];
                                    return Container(
                                      margin: const EdgeInsets.only(bottom: 12),
                                      decoration: BoxDecoration(
                                        color: cardBg,
                                        borderRadius: BorderRadius.circular(12),
                                      ),
                                      child: Row(
                                        children: [
                                          Container(
                                            width: 80,
                                            height: 80,
                                            decoration: BoxDecoration(
                                              borderRadius:
                                                  BorderRadius.circular(8),
                                              image: DecorationImage(
                                                image: NetworkImage(
                                                  product['image'],
                                                ),
                                                fit: BoxFit.cover,
                                              ),
                                            ),
                                          ),
                                          const SizedBox(width: 12),
                                          Expanded(
                                            child: Column(
                                              crossAxisAlignment:
                                                  CrossAxisAlignment.start,
                                              children: [
                                                Text(
                                                  product['name'],
                                                  style: TextStyle(
                                                    fontSize: 16,
                                                    fontWeight: FontWeight.w600,
                                                    color: textColor,
                                                  ),
                                                ),
                                                const SizedBox(height: 4),
                                                Text(
                                                  product['description'],
                                                  style: TextStyle(
                                                    fontSize: 12,
                                                    color: subtitleColor,
                                                  ),
                                                ),
                                                const SizedBox(height: 8),
                                                Text(
                                                  product['price'],
                                                  style: TextStyle(
                                                    fontSize: 16,
                                                    fontWeight: FontWeight.bold,
                                                    color: const Color(
                                                      0xFF137FEC,
                                                    ),
                                                  ),
                                                ),
                                              ],
                                            ),
                                          ),
                                        ],
                                      ),
                                    );
                                  },
                                ),
                              ],
                            ),
                          ),

                          // Offers Section
                          Padding(
                            padding: const EdgeInsets.all(16.0),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  'Current Offers',
                                  style: TextStyle(
                                    fontSize: 18,
                                    fontWeight: FontWeight.bold,
                                    color: textColor,
                                  ),
                                ),
                                const SizedBox(height: 12),
                                ListView.builder(
                                  shrinkWrap: true,
                                  physics: const NeverScrollableScrollPhysics(),
                                  itemCount: _offers.length,
                                  itemBuilder: (context, index) {
                                    final offer = _offers[index];
                                    return Container(
                                      margin: const EdgeInsets.only(bottom: 12),
                                      decoration: BoxDecoration(
                                        color: cardBg,
                                        borderRadius: BorderRadius.circular(12),
                                      ),
                                      child: Padding(
                                        padding: const EdgeInsets.all(16.0),
                                        child: Column(
                                          crossAxisAlignment:
                                              CrossAxisAlignment.start,
                                          children: [
                                            Row(
                                              mainAxisAlignment:
                                                  MainAxisAlignment
                                                      .spaceBetween,
                                              children: [
                                                Expanded(
                                                  child: Text(
                                                    offer['title'],
                                                    style: TextStyle(
                                                      fontSize: 16,
                                                      fontWeight:
                                                          FontWeight.w600,
                                                      color: textColor,
                                                    ),
                                                  ),
                                                ),
                                                Container(
                                                  padding:
                                                      const EdgeInsets.symmetric(
                                                        horizontal: 8,
                                                        vertical: 4,
                                                      ),
                                                  decoration: BoxDecoration(
                                                    color: const Color(
                                                      0xFF10B981,
                                                    ),
                                                    borderRadius:
                                                        BorderRadius.circular(
                                                          12,
                                                        ),
                                                  ),
                                                  child: Text(
                                                    offer['discount'],
                                                    style: const TextStyle(
                                                      fontSize: 12,
                                                      fontWeight:
                                                          FontWeight.bold,
                                                      color: Colors.white,
                                                    ),
                                                  ),
                                                ),
                                              ],
                                            ),
                                            const SizedBox(height: 8),
                                            Text(
                                              offer['description'],
                                              style: TextStyle(
                                                fontSize: 14,
                                                color: subtitleColor,
                                              ),
                                            ),
                                            const SizedBox(height: 8),
                                            Text(
                                              offer['validity'],
                                              style: TextStyle(
                                                fontSize: 12,
                                                color: const Color(0xFF10B981),
                                                fontWeight: FontWeight.w500,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                    );
                                  },
                                ),
                              ],
                            ),
                          ),
                        ],
                      ),
                    ),
                  ),
                ),
              ],
            ),

            // Floating Icons Bar (Reference Implementation Style) - Horizontally Centered
            Positioned(
              bottom: 30,
              left: 0,
              right: 0,
              child: Align(
                alignment: Alignment.center,
                child: Material(
                  elevation: 6,
                  borderRadius: BorderRadius.circular(40),
                  color: Colors.white,
                  child: Container(
                    padding: const EdgeInsets.symmetric(
                      horizontal: 12,
                      vertical: 8,
                    ),
                    decoration: BoxDecoration(
                      borderRadius: BorderRadius.circular(40),
                      color: Colors.white,
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        // Website button
                        if (widget.website != null)
                          IconButton(
                            icon: const FaIcon(
                              FontAwesomeIcons.globe,
                              color: Color(0xFF4285F4),
                              size: 20,
                            ),
                            onPressed: () => _openWebsite(widget.website!),
                          ),

                        // Email button
                        if (widget.email != null)
                          IconButton(
                            icon: const FaIcon(
                              FontAwesomeIcons.envelope,
                              color: Color(0xFF6B7280),
                              size: 20,
                            ),
                            onPressed: () => _openEmail(widget.email!),
                          ),

                        // WhatsApp button
                        IconButton(
                          icon: const FaIcon(
                            FontAwesomeIcons.whatsapp,
                            color: Color(0xFF25D366),
                            size: 20,
                          ),
                          onPressed: () => _openWhatsApp(
                            widget.whatsappNumber ?? widget.phoneNumber,
                          ),
                        ),

                        // Call button
                        IconButton(
                          icon: const FaIcon(
                            FontAwesomeIcons.phone,
                            color: Color(0xFF137FEC),
                            size: 20,
                          ),
                          onPressed: () => _makePhoneCall(widget.phoneNumber),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildImageSlider() {
    return Container(
      height: 250,
      width: double.infinity,
      child: Stack(
        children: [
          // Main image
          PageView.builder(
            key: PageStorageKey<String>('business_image_slider'),
            itemCount: _businessImages.length,
            onPageChanged: (index) {
              if (mounted) {
                setState(() {
                  _currentImageIndex = index;
                });
              }
            },
            itemBuilder: (context, index) {
              return Container(
                width: double.infinity,
                decoration: BoxDecoration(
                  image: DecorationImage(
                    image: NetworkImage(_businessImages[index]),
                    fit: BoxFit.cover,
                  ),
                ),
              );
            },
          ),

          // Image indicators
          Positioned(
            bottom: 16,
            left: 0,
            right: 0,
            child: Row(
              mainAxisAlignment: MainAxisAlignment.center,
              children: List.generate(
                _businessImages.length,
                (index) => Container(
                  margin: const EdgeInsets.symmetric(horizontal: 4),
                  width: 8,
                  height: 8,
                  decoration: BoxDecoration(
                    shape: BoxShape.circle,
                    color: index == _currentImageIndex
                        ? Colors.white
                        : Colors.white.withValues(alpha: 0.5),
                  ),
                ),
              ),
            ),
          ),

          // Business name overlay
          Positioned(
            bottom: 40,
            left: 16,
            right: 16,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  widget.businessName,
                  style: const TextStyle(
                    fontSize: 24,
                    fontWeight: FontWeight.bold,
                    color: Colors.white,
                    shadows: [Shadow(blurRadius: 4, color: Colors.black45)],
                  ),
                ),
                Text(
                  'by ${widget.ownerName}',
                  style: const TextStyle(
                    fontSize: 14,
                    color: Colors.white,
                    shadows: [Shadow(blurRadius: 4, color: Colors.black45)],
                  ),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
