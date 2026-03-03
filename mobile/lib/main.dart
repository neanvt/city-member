import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'services/api_client.dart';
import 'services/auth_service.dart';
import 'services/city_service.dart';
import 'services/organisation_service.dart';
import 'services/member_service.dart';
import 'services/event_service.dart';
import 'services/business_service.dart';
import 'providers/auth_provider.dart';
import 'providers/city_provider.dart';
import 'providers/organisation_provider.dart';
import 'providers/member_provider.dart';
import 'providers/event_provider.dart';
import 'providers/business_provider.dart';
import 'screens/splash_screen.dart';
import 'routes/app_router.dart';

void main() {
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    // Initialize API client and services
    final apiClient = ApiClient();
    final authService = AuthService(apiClient);
    final cityService = CityService(apiClient);
    final organisationService = OrganisationService(apiClient);
    final memberService = MemberService(apiClient);
    final eventService = EventService(apiClient);
    final businessService = BusinessService(apiClient);

    return MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => AuthProvider(authService)),
        ChangeNotifierProvider(create: (_) => CityProvider()),
        ChangeNotifierProvider(
          create: (_) => OrganisationProvider(organisationService),
        ),
        ChangeNotifierProvider(create: (_) => MemberProvider(memberService)),
        ChangeNotifierProvider(create: (_) => EventProvider(eventService)),
        ChangeNotifierProvider(
          create: (_) => BusinessProvider(businessService),
        ),
      ],
      child: MaterialApp(
        title: 'City Member',
        theme: ThemeData(
          primaryColor: const Color(0xFF137FEC),
          scaffoldBackgroundColor: const Color(0xFFF6F7F8),
          fontFamily: 'Inter',
          colorScheme: const ColorScheme.light(
            primary: Color(0xFF137FEC),
            surface: Color(0xFFF6F7F8),
          ),
          textTheme: const TextTheme(
            bodyLarge: TextStyle(color: Color(0xFF374151)),
            bodyMedium: TextStyle(color: Color(0xFF374151)),
          ),
        ),
        darkTheme: ThemeData(
          primaryColor: const Color(0xFF137FEC),
          scaffoldBackgroundColor: const Color(0xFF101922),
          fontFamily: 'Inter',
          colorScheme: const ColorScheme.dark(
            primary: Color(0xFF137FEC),
            surface: Color(0xFF101922),
          ),
          textTheme: const TextTheme(
            bodyLarge: TextStyle(color: Color(0xFFF9FAFB)),
            bodyMedium: TextStyle(color: Color(0xFFF9FAFB)),
          ),
        ),
        themeMode: ThemeMode.system,
        initialRoute: AppRouter.splash,
        onGenerateRoute: AppRouter.generateRoute,
        debugShowCheckedModeBanner: false,
      ),
    );
  }
}

class MyHomePage extends StatefulWidget {
  const MyHomePage({super.key, required this.title});

  // This widget is the home page of your application. It is stateful, meaning
  // that it has a State object (defined below) that contains fields that affect
  // how it looks.

  // This class is the configuration for the state. It holds the values (in this
  // case the title) provided by the parent (in this case the App widget) and
  // used by the build method of the State. Fields in a Widget subclass are
  // always marked "final".

  final String title;

  @override
  State<MyHomePage> createState() => _MyHomePageState();
}

class _MyHomePageState extends State<MyHomePage> {
  int _counter = 0;

  void _incrementCounter() {
    setState(() {
      // This call to setState tells the Flutter framework that something has
      // changed in this State, which causes it to rerun the build method below
      // so that the display can reflect the updated values. If we changed
      // _counter without calling setState(), then the build method would not be
      // called again, and so nothing would appear to happen.
      _counter++;
    });
  }

  @override
  Widget build(BuildContext context) {
    // This method is rerun every time setState is called, for instance as done
    // by the _incrementCounter method above.
    //
    // The Flutter framework has been optimized to make rerunning build methods
    // fast, so that you can just rebuild anything that needs updating rather
    // than having to individually change instances of widgets.
    return Scaffold(
      appBar: AppBar(
        // TRY THIS: Try changing the color here to a specific color (to
        // Colors.amber, perhaps?) and trigger a hot reload to see the AppBar
        // change color while the other colors stay the same.
        backgroundColor: Theme.of(context).colorScheme.inversePrimary,
        // Here we take the value from the MyHomePage object that was created by
        // the App.build method, and use it to set our appbar title.
        title: Text(widget.title),
      ),
      body: Center(
        // Center is a layout widget. It takes a single child and positions it
        // in the middle of the parent.
        child: Column(
          // Column is also a layout widget. It takes a list of children and
          // arranges them vertically. By default, it sizes itself to fit its
          // children horizontally, and tries to be as tall as its parent.
          //
          // Column has various properties to control how it sizes itself and
          // how it positions its children. Here we use mainAxisAlignment to
          // center the children vertically; the main axis here is the vertical
          // axis because Columns are vertical (the cross axis would be
          // horizontal).
          //
          // TRY THIS: Invoke "debug painting" (choose the "Toggle Debug Paint"
          // action in the IDE, or press "p" in the console), to see the
          // wireframe for each widget.
          mainAxisAlignment: MainAxisAlignment.center,
          children: <Widget>[
            const Text('You have pushed the button this many times:'),
            Text(
              '$_counter',
              style: Theme.of(context).textTheme.headlineMedium,
            ),
          ],
        ),
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: _incrementCounter,
        tooltip: 'Increment',
        child: const Icon(Icons.add),
      ), // This trailing comma makes auto-formatting nicer for build methods.
    );
  }
}
