import { Component, OnInit, OnDestroy, ElementRef, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import * as Phaser from 'phaser';
import { GamificationService } from '../../../../core/api/gamification.service';
import { AssignmentsService } from '../../../../core/api/assignments.service';

import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-game',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './game.component.html',
  styleUrls: ['./game.component.scss']
})
export class GameComponent implements OnInit, OnDestroy {
  @ViewChild('container', { static: true }) container!: ElementRef;
  
  assignmentId!: number;
  gameConfig: any;
  game!: Phaser.Game;
  loading = true;
  error = '';

  // Progression tracking
  currentLevelIndex = 0;
  currentChallengeIndex = 0;
  score = 0;
  uiGroup!: Phaser.GameObjects.Group;
  scoreText!: Phaser.GameObjects.Text;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private gamificationService: GamificationService,
    private assignmentsService: AssignmentsService
  ) {}

  ngOnInit(): void {
    this.assignmentId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadGameConfig();
  }

  loadGameConfig(): void {
    this.assignmentsService.getAssignment(this.assignmentId).subscribe({
      next: (assignment) => {
        if (assignment.gameConfig) {
          this.gameConfig = JSON.parse(assignment.gameConfig);
          this.initPhaser();
        } else {
          this.gamificationService.generateGame(this.assignmentId).subscribe({
            next: (resp) => {
              this.gameConfig = resp.gameConfig;
              this.initPhaser();
            },
            error: () => {
              this.error = 'Failed to generate game. Please try again later.';
              this.loading = false;
            }
          });
        }
      },
      error: () => {
        this.error = 'Could not load assignment details.';
        this.loading = false;
      }
    });
  }

  initPhaser(): void {
    this.loading = false;
    const self = this;
    const config: Phaser.Types.Core.GameConfig = {
      type: Phaser.AUTO,
      width: 800,
      height: 600,
      parent: 'game-container',
      physics: {
        default: 'arcade',
        arcade: { gravity: { y: 300, x: 0 }, debug: false }
      },
      scene: {
        preload: function(this: Phaser.Scene) {
            this.load.image('sky', 'https://labs.phaser.io/assets/skies/space3.png');
            this.load.image('ground', 'https://labs.phaser.io/assets/sprites/platform.png');
            this.load.spritesheet('dude', 'https://labs.phaser.io/assets/sprites/dude.png', { frameWidth: 32, frameHeight: 48 });
        },
        create: function(this: Phaser.Scene) {
            self.createScene(this);
        },
        update: function(this: Phaser.Scene) {}
      }
    };

    this.game = new Phaser.Game(config);
  }

  private createScene(scene: Phaser.Scene) {
    const config = this.gameConfig;
    
    scene.add.image(400, 300, 'sky').setScale(2);
    const platforms = scene.physics.add.staticGroup();
    platforms.create(400, 568, 'ground').setScale(2).refreshBody();

    const player = scene.physics.add.sprite(100, 450, 'dude');
    player.setBounce(0.2);
    player.setCollideWorldBounds(true);
    scene.physics.add.collider(player, platforms);
    
    // UI Setup
    this.uiGroup = scene.add.group();
    this.scoreText = scene.add.text(16, 16, `Score: 0`, { fontSize: '24px', color: '#fff' });
    
    scene.add.text(400, 40, config?.gameTitle || 'AI Mission', { 
        fontSize: '28px', color: '#ffcc00', fontStyle: 'bold' 
    }).setOrigin(0.5);

    this.showChallenge(scene, player);
  }

  private showChallenge(scene: Phaser.Scene, player: Phaser.Physics.Arcade.Sprite) {
    this.uiGroup.clear(true, true);
    
    const level = this.gameConfig?.levels?.[this.currentLevelIndex];
    const challenge = level?.challenges?.[this.currentChallengeIndex];

    if (!challenge) {
        this.handleVictory(scene);
        return;
    }

    // AI Narration (Voice)
    if (challenge.narrationScript) {
        this.speakNarration(challenge.narrationScript);
    }

    const questionText = scene.add.text(400, 200, challenge.question, { 
        fontSize: '22px', 
        color: '#ffffff',
        backgroundColor: 'rgba(0,0,0,0.7)',
        padding: { x: 15, y: 15 },
        wordWrap: { width: 600 }
    }).setOrigin(0.5);
    this.uiGroup.add(questionText);

    challenge.options?.forEach((opt: string, i: number) => {
        const optBtn = scene.add.text(400, 300 + (i * 50), opt, { 
            fontSize: '18px', 
            color: '#fff',
            backgroundColor: '#2c3e50',
            padding: { x: 20, y: 10 },
            fixedWidth: 400,
            align: 'center'
        }).setOrigin(0.5).setInteractive({ useHandCursor: true });

        optBtn.on('pointerover', () => optBtn.setStyle({ backgroundColor: '#34495e' }));
        optBtn.on('pointerout', () => optBtn.setStyle({ backgroundColor: '#2c3e50' }));

        optBtn.on('pointerdown', () => {
            if (opt === challenge.correctAnswer) {
                this.score += 10;
                this.scoreText.setText(`Score: ${this.score}`);
                optBtn.setStyle({ backgroundColor: '#27ae60' });
                
                // Animate player moving right
                player.setVelocityX(200);
                scene.time.delayedCall(1000, () => {
                    player.setVelocityX(0);
                    this.nextChallenge(scene, player);
                });
            } else {
                optBtn.setStyle({ backgroundColor: '#c0392b' });
                scene.cameras.main.shake(200, 0.01);
            }
        });
        
        this.uiGroup.add(optBtn);
    });
  }

  private speakNarration(text: string) {
    // Fallback to Web Speech API if ElevenLabs URI not provided
    if ('speechSynthesis' in window) {
      window.speechSynthesis.cancel();
      const utterance = new SpeechSynthesisUtterance(text);
      utterance.rate = 0.9;
      utterance.pitch = 1.1;
      window.speechSynthesis.speak(utterance);
    }
  }

  private nextChallenge(scene: Phaser.Scene, player: Phaser.Physics.Arcade.Sprite) {
    this.currentChallengeIndex++;
    
    const level = this.gameConfig?.levels?.[this.currentLevelIndex];
    if (this.currentChallengeIndex >= (level?.challenges?.length || 0)) {
        this.currentChallengeIndex = 0;
        this.currentLevelIndex++;
    }

    this.showChallenge(scene, player);
  }

  private handleVictory(scene: Phaser.Scene) {
    scene.add.rectangle(400, 300, 800, 600, 0x000000, 0.8);
    scene.add.text(400, 250, 'MISSION COMPLETE!', { 
        fontSize: '48px', color: '#f1c40f', fontStyle: 'bold' 
    }).setOrigin(0.5);

    scene.add.text(400, 320, `Final Score: ${this.score}`, { 
        fontSize: '32px', color: '#fff' 
    }).setOrigin(0.5);

    const submitBtn = scene.add.text(400, 450, 'SUBMIT SCORE', { 
        fontSize: '24px', backgroundColor: '#27ae60', padding: { x: 20, y: 10 } 
    }).setOrigin(0.5).setInteractive({ useHandCursor: true });

    submitBtn.on('pointerdown', () => {
        this.submitGameScore();
    });
  }

  private submitGameScore() {
    this.gamificationService.submitScore(this.assignmentId, this.score).subscribe({
        next: () => {
          alert('Great job! Your score has been recorded on the leaderboard.');
          this.router.navigate(['/student/assignments']);
        },
        error: (err) => {
          console.error('Submission failed', err);
          alert('Failed to record score. Please try again.');
        }
    });
  }

  ngOnDestroy(): void {
    if (this.game) {
      this.game.destroy(true);
    }
  }
}
