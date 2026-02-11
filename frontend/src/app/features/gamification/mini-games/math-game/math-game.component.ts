import { Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import Phaser from 'phaser';
import { MathBlasterScene } from './phaser/math-blaster.scene';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-math-game',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './math-game.component.html',
  styleUrls: ['./math-game.component.scss']
})
export class MathGameComponent implements OnInit, OnDestroy {
  @ViewChild('gameContainer', { static: true }) gameContainer!: ElementRef;
  private phaserGame?: Phaser.Game;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.startGame();
  }

  private startGame() {
    const config: Phaser.Types.Core.GameConfig = {
      type: Phaser.AUTO,
      width: 800,
      height: 600,
      physics: { default: 'arcade', arcade: { debug: false } },
      parent: this.gameContainer.nativeElement,
      scene: [MathBlasterScene],
      backgroundColor: '#000'
    };

    this.phaserGame = new Phaser.Game(config);

    // optional: listen for badge event
    const scene = this.phaserGame.scene.getScene('MathBlasterScene') as MathBlasterScene;
    scene.events.on('badge-earned', (badge: string) => {
      console.log(`Badge earned: ${badge}`);
    });
  }

  ngOnDestroy(): void {
    this.phaserGame?.destroy(true);
  }
}
