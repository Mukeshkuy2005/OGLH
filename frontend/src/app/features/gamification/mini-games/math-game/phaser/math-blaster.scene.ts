import Phaser from 'phaser';

interface QuizQuestion {
  question: string;
  options: number[];
  correct: number;
}

export class MathBlasterScene extends Phaser.Scene {
  private player?: Phaser.Physics.Arcade.Sprite;
  private cursors?: Phaser.Types.Input.Keyboard.CursorKeys;
  private bullets!: Phaser.Physics.Arcade.Group;
  private asteroids!: Phaser.Physics.Arcade.Group;
  private currentQuestion!: QuizQuestion;
  private scoreText!: Phaser.GameObjects.Text;
  private score = 0;
  private streak = 0;

  constructor() {
    super({ key: 'MathBlasterScene' });
  }

  preload() {
    this.load.image('ship', 'assets/ship.png');
    this.load.image('bullet', 'assets/bullet.png');
    this.load.image('asteroid', 'assets/asteroid.png');
  }

  create() {
    // Player setup
    this.player = this.physics.add.sprite(400, 550, 'ship').setCollideWorldBounds(true);
    // keyboard may be available on the input system — assert non-null to satisfy TS
    this.cursors = this.input.keyboard!.createCursorKeys();

    // Groups
    this.bullets = this.physics.add.group({
      classType: Phaser.Physics.Arcade.Image,
      runChildUpdate: true,
    });

    this.asteroids = this.physics.add.group();

    // Text
    this.scoreText = this.add.text(20, 20, 'Score: 0', { fontSize: '20px', color: '#fff' });

    // Initialize question
    this.nextQuestion();

    // Spawn asteroids periodically
    this.time.addEvent({ delay: 3000, callback: this.spawnAsteroids, callbackScope: this, loop: true });

    // Collision handler
    // Arcade overlap: callback parameters can be different runtime types — cast inside handler
    this.physics.add.overlap(
      this.bullets,
      this.asteroids,
      (bullet, asteroid) => this.handleHit(bullet as any, asteroid as any),
      undefined,
      this
    );
  }

  override update() {
    // Ensure player and cursors exist before using
    if (!this.player || !this.cursors) return;

    // Movement
    if (this.cursors.left?.isDown) {
      this.player.setVelocityX(-300);
    } else if (this.cursors.right?.isDown) {
      this.player.setVelocityX(300);
    } else {
      this.player.setVelocityX(0);
    }

    // Shooting
    const spaceKey = this.cursors.space;
    if (spaceKey && Phaser.Input.Keyboard.JustDown(spaceKey)) {
      this.fireBullet();
    }
  }

  private fireBullet() {
    if (!this.player) return;

    const bullet = this.bullets.get(this.player.x, this.player.y - 20, 'bullet') as Phaser.Physics.Arcade.Image | null;
    if (!bullet) return;

    bullet.setActive(true).setVisible(true);
    bullet.setVelocityY(-400);
  }

  private spawnAsteroids() {
    this.asteroids.clear(true, true);

    if (!this.currentQuestion || !this.currentQuestion.options) return;

    this.currentQuestion.options.forEach((num, i) => {
      const x = 100 + i * 150;
      const asteroid = this.asteroids.create(x, 50, 'asteroid') as Phaser.Physics.Arcade.Sprite;
      asteroid.setData('value', num);
      this.add.text(x - 15, 50, String(num), { fontSize: '16px', color: '#fff' });
      asteroid.setVelocityY(100);
    });
  }

  private handleHit(bulletObj: any, asteroidObj: any) {
    const bullet = bulletObj as Phaser.Physics.Arcade.Image;
    const asteroid = asteroidObj as Phaser.Physics.Arcade.Sprite;

    if (!bullet.active || !asteroid.active) return;

    const value = asteroid.getData('value');
    bullet.destroy();
    asteroid.destroy();

    if (value === this.currentQuestion.correct) {
      this.score += 10;
      this.streak++;
      if (this.streak % 5 === 0) {
        this.events.emit('badge-earned', '5-streak');
      }
      this.scoreText.setText(`Score: ${this.score}`);
      this.nextQuestion();
    } else {
      this.streak = 0;
    }
  }

  private nextQuestion() {
    const a = Phaser.Math.Between(2, 9);
    const b = Phaser.Math.Between(2, 9);
    const correct = a * b;
    const options = Phaser.Utils.Array.Shuffle([correct, correct + 1, correct - 1, correct + 2]);
    this.currentQuestion = { question: `${a} × ${b} = ?`, options, correct };
  }
}
