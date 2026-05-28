#import <AVFoundation/AVFoundation.h>
#import <Speech/Speech.h>
#import <UIKit/UIKit.h>

extern "C" void UnitySendMessage(const char* obj, const char* method, const char* msg);

static NSString* gUnityObjectName = @"MaasVoiceCommandListener";
static SFSpeechRecognizer* gRecognizer = nil;
static SFSpeechAudioBufferRecognitionRequest* gRequest = nil;
static SFSpeechRecognitionTask* gTask = nil;
static AVAudioEngine* gAudioEngine = nil;
static BOOL gEngineRunning = NO;
static BOOL gMicTapInstalled = NO;

static void VrSpeech_SendToUnity(NSString* text) {
    if (text == nil || text.length == 0 || gUnityObjectName == nil)
        return;
    UnitySendMessage([gUnityObjectName UTF8String], "OnNativeSpeechResult", [text UTF8String]);
}

static void VrSpeech_StopEngine(void) {
    gEngineRunning = NO;

    if (gAudioEngine != nil) {
        if (gAudioEngine.isRunning)
            [gAudioEngine stop];

        if (gMicTapInstalled) {
            [[gAudioEngine inputNode] removeTapOnBus:0];
            gMicTapInstalled = NO;
        }

        gAudioEngine = nil;
    }

    if (gRequest != nil) {
        [gRequest endAudio];
        gRequest = nil;
    }

    if (gTask != nil) {
        [gTask cancel];
        gTask = nil;
    }

    gRecognizer = nil;
}

static void VrSpeech_StartEngine(void) {
    VrSpeech_StopEngine();

    if (@available(iOS 13.0, *)) {
        gRecognizer = [[SFSpeechRecognizer alloc] initWithLocale:[NSLocale localeWithLocaleIdentifier:@"pt-BR"]];
    } else {
        gRecognizer = [[SFSpeechRecognizer alloc] initWithLocale:[NSLocale localeWithLocaleIdentifier:@"pt_BR"]];
    }

    if (gRecognizer == nil || !gRecognizer.isAvailable) {
        NSLog(@"[VrSpeech] Reconhecedor indisponível.");
        return;
    }

    NSError* sessionError = nil;
    AVAudioSession* session = [AVAudioSession sharedInstance];
    [session setCategory:AVAudioSessionCategoryPlayAndRecord
             withOptions:AVAudioSessionCategoryOptionDefaultToSpeaker | AVAudioSessionCategoryOptionAllowBluetooth
                   error:&sessionError];
    [session setMode:AVAudioSessionModeDefault error:&sessionError];
    [session setActive:YES withOptions:AVAudioSessionSetActiveOptionNotifyOthersOnDeactivation error:&sessionError];
    if (sessionError != nil)
        NSLog(@"[VrSpeech] AVAudioSession: %@", sessionError);

    gAudioEngine = [[AVAudioEngine alloc] init];
    gRequest = [[SFSpeechAudioBufferRecognitionRequest alloc] init];
    gRequest.shouldReportPartialResults = YES;

    AVAudioInputNode* input = gAudioEngine.inputNode;
    if (input == nil) {
        NSLog(@"[VrSpeech] Sem microfone.");
        return;
    }

    [input installTapOnBus:0 bufferSize:1024 format:[input outputFormatForBus:0] block:^(AVAudioPCMBuffer* buffer, AVAudioTime* when) {
        if (gRequest != nil)
            [gRequest appendAudioPCMBuffer:buffer];
    }];
    gMicTapInstalled = YES;

    [gAudioEngine prepare];
    NSError* startError = nil;
    [gAudioEngine startAndReturnError:&startError];
    if (startError != nil) {
        NSLog(@"[VrSpeech] Falha ao iniciar áudio: %@", startError);
        VrSpeech_StopEngine();
        return;
    }

    __weak SFSpeechRecognizer* weakRecognizer = gRecognizer;
    gTask = [gRecognizer recognitionTaskWithRequest:gRequest
                                      resultHandler:^(SFSpeechRecognitionResult* result, NSError* error) {
        if (result != nil) {
            NSString* text = result.bestTranscription.formattedString;
            if (text.length > 0)
                VrSpeech_SendToUnity(text);
        }

        if (error != nil) {
            NSLog(@"[VrSpeech] Erro reconhecimento: %@", error);
            if (gEngineRunning && weakRecognizer != nil) {
                dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(0.35 * NSEC_PER_SEC)),
                               dispatch_get_main_queue(), ^{
                    if (gEngineRunning)
                        VrSpeech_StartEngine();
                });
            }
        }
    }];

    gEngineRunning = YES;
    NSLog(@"[VrSpeech] Escuta ativa.");
}

extern "C" {

void VrSpeech_SetListenerObject(const char* objectName) {
    if (objectName == nil)
        return;
    gUnityObjectName = [NSString stringWithUTF8String:objectName];
}

bool VrSpeech_IsSupported(void) {
    return [SFSpeechRecognizer class] != nil;
}

void VrSpeech_RequestAuthorization(void) {
    [SFSpeechRecognizer requestAuthorization:^(SFSpeechRecognizerAuthorizationStatus status) {
        if (status == SFSpeechRecognizerAuthorizationStatusAuthorized) {
            [AVCaptureDevice requestAccessForMediaType:AVMediaTypeAudio completionHandler:^(BOOL granted) {
                NSLog(@"[VrSpeech] Microfone %@.", granted ? @"ok" : @"negado");
            }];
        }
    }];
}

void VrSpeech_StartListening(void) {
    dispatch_async(dispatch_get_main_queue(), ^{
        if (SFSpeechRecognizer.authorizationStatus == SFSpeechRecognizerAuthorizationStatusNotDetermined) {
            [SFSpeechRecognizer requestAuthorization:^(SFSpeechRecognizerAuthorizationStatus status) {
                if (status == SFSpeechRecognizerAuthorizationStatusAuthorized)
                    VrSpeech_StartEngine();
            }];
            return;
        }

        if (SFSpeechRecognizer.authorizationStatus != SFSpeechRecognizerAuthorizationStatusAuthorized) {
            NSLog(@"[VrSpeech] Autorização de fala negada (%ld).",
                  (long)SFSpeechRecognizer.authorizationStatus);
            return;
        }

        VrSpeech_StartEngine();
    });
}

void VrSpeech_StopListening(void) {
    dispatch_async(dispatch_get_main_queue(), ^{
        VrSpeech_StopEngine();
    });
}

}
